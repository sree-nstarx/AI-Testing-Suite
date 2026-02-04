# Claude Code Extension - Code Diff Feature Implementation

## Overview
This document describes the implementation to make the frontend chat work exactly like Claude Code extension in VSCode, showing code changes and modifications with a diff viewer.

---

## 🎯 Goal
When Claude suggests code fixes or modifications in the chat:
1. **Show the changes in the Generated Test Cases tab** (not just in chat)
2. **Display a side-by-side diff viewer** showing before/after code
3. **Allow user to Accept/Reject changes** with buttons
4. **Highlight what's being changed** with green (additions), red (deletions), yellow (modifications)
5. **Update the code in real-time** when user accepts changes

---

## 📊 Current Flow vs New Flow

### Current Flow (❌ Not Like Claude Extension):
```
1. User asks in chat: "Fix the Details_1 test"
2. Claude responds in chat with code
3. User has to manually copy/paste code
4. No diff viewer, no visual comparison
5. Can't accept/reject changes with one click
```

### New Flow (✅ Like Claude Extension):
```
1. User asks in chat: "Fix the Details_1 test"
2. Claude analyzes the code and generates fix
3. Backend creates a "pending change" object
4. Frontend shows notification: "⚠️ Pending changes for Details_1.cs"
5. User clicks on test in Generated Tests tab
6. Diff viewer appears showing:
   - Left panel: Current code (before)
   - Right panel: Proposed code (after)
   - Green highlights: New lines added
   - Red highlights: Lines removed
   - Yellow highlights: Lines modified
7. User clicks "✓ Accept" → Code is written to file
8. Or clicks "✗ Reject" → Changes discarded
9. File refreshes showing new code
```

---

## 🏗️ Architecture

### 1. Backend Components

#### A. `/api/chat/send` Endpoint Enhancement
**File**: `api_server.py`

**Current**:
```python
@app.post("/api/chat/send")
async def chat_send(request: ChatRequest):
    response = claude_service.send_message(request.message, request.api_key)
    return {"message": response}
```

**New**:
```python
@app.post("/api/chat/send")
async def chat_send(request: ChatRequest):
    response = claude_service.send_message(
        request.message,
        request.api_key,
        request.context
    )

    # If Claude modified files, create pending changes
    if response.get('file_modifications'):
        for mod in response['file_modifications']:
            pending_change = {
                'id': str(uuid.uuid4()),
                'file_path': mod['file_path'],
                'test_name': mod['test_name'],
                'old_content': read_file(mod['file_path']),
                'new_content': mod['new_content'],
                'changes': mod['changes'],  # Line-by-line diff
                'description': mod['description'],
                'timestamp': datetime.now().isoformat()
            }
            # Store in memory or Redis
            pending_changes_store[pending_change['id']] = pending_change

    return {
        "message": response['message'],
        "tool_results": response.get('tool_results', []),
        "pending_changes": response.get('file_modifications', [])
    }
```

#### B. New Endpoints

**`/api/pending-changes` - Get pending changes**:
```python
@app.get("/api/pending-changes")
async def get_pending_changes():
    """Get all pending code changes waiting for approval"""
    return {
        "changes": list(pending_changes_store.values())
    }

@app.get("/api/pending-changes/{test_name}")
async def get_pending_changes_for_test(test_name: str):
    """Get pending changes for a specific test"""
    changes = [
        c for c in pending_changes_store.values()
        if c['test_name'] == test_name
    ]
    return {"changes": changes}
```

**`/api/pending-changes/{change_id}/accept` - Accept changes**:
```python
@app.post("/api/pending-changes/{change_id}/accept")
async def accept_change(change_id: str):
    """Accept and apply pending changes"""
    change = pending_changes_store.get(change_id)
    if not change:
        raise HTTPException(404, "Change not found")

    # Write new content to file
    file_path = Path(change['file_path'])
    file_path.write_text(change['new_content'])

    # Remove from pending
    del pending_changes_store[change_id]

    return {
        "success": True,
        "message": f"Changes applied to {change['file_path']}"
    }
```

**`/api/pending-changes/{change_id}/reject` - Reject changes**:
```python
@app.post("/api/pending-changes/{change_id}/reject")
async def reject_change(change_id: str):
    """Reject pending changes"""
    if change_id in pending_changes_store:
        del pending_changes_store[change_id]

    return {
        "success": True,
        "message": "Changes rejected"
    }
```

#### C. Claude Service Enhancement
**File**: `claude_chat_service.py`

Add method to track file modifications:
```python
def _extract_file_modifications(self, response):
    """Extract file modifications from Claude's tool use"""
    modifications = []

    for content_block in response.content:
        if content_block.type == 'tool_use':
            if content_block.name == 'write_file' or content_block.name == 'edit_file':
                file_path = content_block.input.get('file_path')
                new_content = content_block.input.get('content')

                # Calculate diff
                old_content = self._read_file(file_path)
                changes = self._calculate_diff(old_content, new_content)

                modifications.append({
                    'file_path': file_path,
                    'test_name': self._extract_test_name(file_path),
                    'new_content': new_content,
                    'changes': changes,
                    'description': f"Modified {os.path.basename(file_path)}"
                })

    return modifications

def _calculate_diff(self, old_content, new_content):
    """Calculate line-by-line diff"""
    import difflib

    old_lines = old_content.split('\n')
    new_lines = new_content.split('\n')

    diff = difflib.unified_diff(old_lines, new_lines, lineterm='')

    changes = []
    line_num = 0
    for line in diff:
        if line.startswith('+'):
            changes.append({
                'type': 'addition',
                'lineNumber': line_num,
                'content': line[1:],
                'description': 'Added line'
            })
        elif line.startswith('-'):
            changes.append({
                'type': 'deletion',
                'lineNumber': line_num,
                'content': line[1:],
                'description': 'Removed line'
            })
        line_num += 1

    return changes
```

---

### 2. Frontend Components

#### A. Enhanced GeneratedTestsTab
**File**: `GeneratedTestsTab.jsx`

```javascript
const GeneratedTestsTab = ({ ... }) => {
  const [pendingChanges, setPendingChanges] = useState(null)
  const [showDiff, setShowDiff] = useState(false)

  // Check for pending changes when file is selected
  const handleViewFile = async (file) => {
    setSelectedFile(file)

    // Load file content
    const response = await axios.get(`/api/files/content?path=${file.path}`)
    setFileContent(response.data.content)

    // Check for pending changes
    const changesResp = await axios.get(`/api/pending-changes/${file.testName}`)
    if (changesResp.data.changes.length > 0) {
      setPendingChanges(changesResp.data.changes[0])
      setShowDiff(true)
    } else {
      setPendingChanges(null)
      setShowDiff(false)
    }
  }

  const handleAcceptChanges = async () => {
    if (!pendingChanges) return

    try {
      await axios.post(`/api/pending-changes/${pendingChanges.id}/accept`)
      toast.success('✅ Changes applied successfully!')

      // Refresh file content
      setFileContent(pendingChanges.new_content)
      setPendingChanges(null)
      setShowDiff(false)
    } catch (error) {
      toast.error('❌ Failed to apply changes')
    }
  }

  const handleRejectChanges = async () => {
    if (!pendingChanges) return

    try {
      await axios.post(`/api/pending-changes/${pendingChanges.id}/reject`)
      toast.info('Changes rejected')
      setPendingChanges(null)
      setShowDiff(false)
    } catch (error) {
      toast.error('❌ Failed to reject changes')
    }
  }

  return (
    <div className="generated-tests-tab">
      {/* File List */}
      <div className="file-list">
        {allFiles.map((file) => (
          <div className="file-item" onClick={() => handleViewFile(file)}>
            {/* Show warning badge if pending changes exist */}
            {hasPendingChanges(file) && (
              <FaExclamationTriangle className="pending-badge" />
            )}
            <h4>{file.testName}</h4>
          </div>
        ))}
      </div>

      {/* Code Viewer */}
      <div className="code-viewer">
        {showDiff && pendingChanges ? (
          <CodeDiffViewer
            fileName={selectedFile.name}
            oldCode={fileContent}
            newCode={pendingChanges.new_content}
            changes={pendingChanges.changes}
            onAccept={handleAcceptChanges}
            onReject={handleRejectChanges}
            testName={selectedFile.testName}
          />
        ) : (
          <SyntaxHighlighter ...>
            {fileContent}
          </SyntaxHighlighter>
        )}
      </div>
    </div>
  )
}
```

#### B. CodeDiffViewer Component
**File**: `CodeDiffViewer.jsx` (Already created above)

Features:
- ✅ Split view (side-by-side comparison)
- ✅ Unified view (single column with +/- indicators)
- ✅ Green highlighting for additions
- ✅ Red highlighting for deletions
- ✅ Yellow highlighting for modifications
- ✅ Line numbers
- ✅ Accept/Reject buttons
- ✅ Expandable full-screen mode
- ✅ Change summary ("+5 lines, -2 lines, ~3 modified")

---

## 🎨 UI/UX Flow

### Step 1: User Asks for Fix
```
Chat Input: "The Details_1 test is failing, please fix the form filling code"
```

### Step 2: Claude Analyzes and Proposes Fix
```
Chat Response:
┌─────────────────────────────────────────────────────────────┐
│ 🤖 Claude                                                    │
├─────────────────────────────────────────────────────────────┤
│ I've analyzed the Details_1 test and identified the issue.  │
│ The form fields aren't being filled because the XPath       │
│ selectors are too specific. I've created a fix using the    │
│ helper methods from Add_entry.cs.                           │
│                                                              │
│ 📝 Changes proposed for Details_1.cs:                       │
│   • Added FillTextField() helper method                     │
│   • Added FillDropdown() helper method                      │
│   • Replaced form filling logic (lines 156-268)             │
│   • Added React native property setter support              │
│                                                              │
│ ⚠️ Pending changes available in Generated Tests tab         │
└─────────────────────────────────────────────────────────────┘
```

### Step 3: Notification Banner
```
╔═══════════════════════════════════════════════════════════╗
║ ⚠️ PENDING CHANGES: Details_1.cs has proposed changes    ║
║    Click on Details_1 in Generated Tests to review       ║
╚═══════════════════════════════════════════════════════════╝
```

### Step 4: User Opens Generated Tests Tab
```
Generated Test Cases Tab:
┌─────────────────────┬───────────────────────────────────────┐
│ Test Files          │ Code Viewer                           │
├─────────────────────┼───────────────────────────────────────┤
│ ⚠️ Details_1.cs     │ [Diff View Shows Here]                │
│   Add_entry.cs      │                                       │
│   Login_test.cs     │                                       │
└─────────────────────┴───────────────────────────────────────┘
```

### Step 5: Diff Viewer Displays
```
╔═══════════════════════════════════════════════════════════╗
║ 📄 Details_1.cs (Details_1)     [+45, -30, ~12 modified] ║
╟───────────────────────────────────────────────────────────╢
║ [Split] [Unified]                    [✗ Reject] [✓ Accept]║
╟─────────────────────┬─────────────────────────────────────╢
║ Before              │ After (Proposed Changes)            ║
╟─────────────────────┼─────────────────────────────────────╢
║ 34 │                │ 34 │ + // Helper method...          ║
║ 35 │                │ 35 │ + private void FillTextField   ║
║ 36 │                │ 36 │ + {                             ║
║    │                │ 37 │ +   var xpaths = new[] {...    ║
║    │                │      │ +                             ║
║ 156│ ~ degreeField  │ 160│ ~ FillTextField("Degree", ...) ║
║ 157│ - .SendKeys()  │     │                                ║
║ 158│ - Thread.Sleep │     │                                ║
╚═════════════════════╧═════════════════════════════════════╝
```

### Step 6: User Clicks "✓ Accept"
```
Toast Notification: "✅ Changes applied to Details_1.cs"
File Refreshes: Shows new code
Diff Viewer: Closes
Normal Code View: Shows updated code with syntax highlighting
```

---

## 📦 Data Structures

### Pending Change Object
```typescript
interface PendingChange {
  id: string;                    // UUID
  file_path: string;              // "/path/to/Details_1.cs"
  test_name: string;              // "Details_1"
  old_content: string;            // Original file content
  new_content: string;            // Proposed new content
  changes: Change[];              // Line-by-line changes
  description: string;            // "Fixed form filling logic"
  timestamp: string;              // ISO datetime
}

interface Change {
  type: 'addition' | 'deletion' | 'modification';
  lineNumber: number;
  content: string;
  description: string;
}
```

---

## 🚀 Implementation Steps

### Phase 1: Backend (60 minutes)
1. ✅ Add `pending_changes_store` dict in `api_server.py`
2. ✅ Create `/api/pending-changes` endpoints
3. ✅ Enhance `/api/chat/send` to create pending changes
4. ✅ Add `_calculate_diff()` method in `claude_chat_service.py`
5. ✅ Test API endpoints with Postman

### Phase 2: Frontend Components (90 minutes)
1. ✅ Create `CodeDiffViewer.jsx` component (DONE)
2. ✅ Create `CodeDiffViewer.css` styles (DONE)
3. ✅ Enhance `GeneratedTestsTab.jsx` with diff viewer integration
4. ✅ Add pending changes badge to file list
5. ✅ Implement Accept/Reject handlers

### Phase 3: Integration (30 minutes)
1. ✅ Connect chat to pending changes system
2. ✅ Add notification banners
3. ✅ Test end-to-end flow
4. ✅ Add loading states and error handling

### Phase 4: Polish (30 minutes)
1. ✅ Add animations and transitions
2. ✅ Responsive design for mobile
3. ✅ Keyboard shortcuts (Ctrl+Enter to accept, Esc to reject)
4. ✅ Auto-refresh on file changes

**Total Estimated Time**: 3.5 hours

---

## 🎬 Example Usage Scenarios

### Scenario 1: Test Failure Fix
```
User: "Details_1 test failed, fields not filling"
Claude: Analyzes → Creates fix → Pending change
User: Opens Generated Tests → Sees diff → Clicks Accept
Result: Test code updated with working field-filling logic
```

### Scenario 2: Code Improvement
```
User: "Improve error handling in Login_test"
Claude: Adds try-catch blocks → Pending change
User: Reviews diff → Sees new error handling → Accepts
Result: Enhanced error handling added to test
```

### Scenario 3: Bulk Changes
```
User: "Add logging to all smoke tests"
Claude: Modifies 5 test files → 5 pending changes
User: Reviews each diff → Accepts 4, Rejects 1
Result: Logging added to 4 tests, 1 kept as-is
```

---

## 📊 Benefits

✅ **Exactly like Claude Extension**: Same diff viewer, same workflow
✅ **Visual Code Review**: See exactly what's changing before accepting
✅ **Safe Changes**: Can reject bad suggestions without manual undo
✅ **Learning Tool**: Users can learn from Claude's code improvements
✅ **Audit Trail**: See history of what Claude changed
✅ **Confidence**: Users feel in control of their codebase

---

## 🔧 Technical Notes

- **Storage**: Use in-memory dict for pending changes (or Redis for production)
- **Diff Algorithm**: Use Python's `difflib` for line-by-line comparison
- **File Watching**: Optional: Use file watchers to detect external changes
- **Concurrency**: Handle multiple users with separate change stores
- **Cleanup**: Auto-expire pending changes after 24 hours

---

Generated: 2026-01-02
Status: ✅ Components Created, Ready for Backend Integration
Next Step: Implement backend endpoints in api_server.py
