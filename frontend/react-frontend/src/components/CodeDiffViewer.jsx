import React, { useState } from 'react';
import { Prism as SyntaxHighlighter } from 'react-syntax-highlighter';
import { vscDarkPlus } from 'react-syntax-highlighter/dist/esm/styles/prism';
import { FaCheck, FaTimes, FaCode, FaExpand, FaCompress } from 'react-icons/fa';
import '../styles/CodeDiffViewer.css';

const CodeDiffViewer = ({
  fileName,
  oldCode,
  newCode,
  changes,
  onAccept,
  onReject,
  testName
}) => {
  const [viewMode, setViewMode] = useState('split'); // 'split' or 'unified'
  const [isExpanded, setIsExpanded] = useState(false);

  // Parse changes to highlight modified lines
  const parseChanges = () => {
    if (!changes || changes.length === 0) {
      return { additions: [], deletions: [], modifications: [] };
    }

    const additions = [];
    const deletions = [];
    const modifications = [];

    changes.forEach(change => {
      if (change.type === 'addition') {
        additions.push(change.lineNumber);
      } else if (change.type === 'deletion') {
        deletions.push(change.lineNumber);
      } else if (change.type === 'modification') {
        modifications.push(change.lineNumber);
      }
    });

    return { additions, deletions, modifications };
  };

  const { additions, deletions, modifications } = parseChanges();

  // Create line-by-line diff
  const createLineDiff = () => {
    const oldLines = oldCode.split('\n');
    const newLines = newCode.split('\n');
    const maxLines = Math.max(oldLines.length, newLines.length);

    const diffLines = [];
    for (let i = 0; i < maxLines; i++) {
      const oldLine = oldLines[i] || '';
      const newLine = newLines[i] || '';

      let status = 'unchanged';
      if (!oldLines[i] && newLines[i]) {
        status = 'added';
      } else if (oldLines[i] && !newLines[i]) {
        status = 'removed';
      } else if (oldLines[i] !== newLines[i]) {
        status = 'modified';
      }

      diffLines.push({
        lineNumber: i + 1,
        oldLine,
        newLine,
        status
      });
    }

    return diffLines;
  };

  const diffLines = createLineDiff();

  const getChangeSummary = () => {
    const added = diffLines.filter(l => l.status === 'added').length;
    const removed = diffLines.filter(l => l.status === 'removed').length;
    const modified = diffLines.filter(l => l.status === 'modified').length;

    const summary = [];
    if (added > 0) summary.push(`+${added} lines`);
    if (removed > 0) summary.push(`-${removed} lines`);
    if (modified > 0) summary.push(`~${modified} modified`);

    return summary.join(', ');
  };

  return (
    <div className={`code-diff-viewer ${isExpanded ? 'expanded' : ''}`}>
      <div className="diff-header">
        <div className="diff-title">
          <FaCode />
          <span className="file-name">{fileName}</span>
          {testName && <span className="test-name">({testName})</span>}
        </div>

        <div className="diff-stats">
          <span className="change-summary">{getChangeSummary()}</span>
        </div>

        <div className="diff-controls">
          <div className="view-mode-toggle">
            <button
              className={viewMode === 'split' ? 'active' : ''}
              onClick={() => setViewMode('split')}
              title="Split view"
            >
              Split
            </button>
            <button
              className={viewMode === 'unified' ? 'active' : ''}
              onClick={() => setViewMode('unified')}
              title="Unified view"
            >
              Unified
            </button>
          </div>

          <button
            className="expand-btn"
            onClick={() => setIsExpanded(!isExpanded)}
            title={isExpanded ? 'Collapse' : 'Expand'}
          >
            {isExpanded ? <FaCompress /> : <FaExpand />}
          </button>

          {onReject && (
            <button className="btn-reject" onClick={onReject} title="Reject changes">
              <FaTimes /> Reject
            </button>
          )}

          {onAccept && (
            <button className="btn-accept" onClick={onAccept} title="Accept changes">
              <FaCheck /> Accept
            </button>
          )}
        </div>
      </div>

      <div className="diff-content">
        {viewMode === 'split' ? (
          <div className="split-view">
            <div className="code-panel old-code">
              <div className="panel-header">Before</div>
              <div className="code-lines">
                {diffLines.map((line, idx) => (
                  <div
                    key={`old-${idx}`}
                    className={`code-line ${line.status === 'removed' ? 'line-removed' : ''} ${line.status === 'modified' ? 'line-modified' : ''}`}
                  >
                    <span className="line-number">{line.oldLine ? line.lineNumber : ''}</span>
                    <span className="line-marker">
                      {line.status === 'removed' ? '-' : line.status === 'modified' ? '~' : ' '}
                    </span>
                    <pre className="line-content">{line.oldLine}</pre>
                  </div>
                ))}
              </div>
            </div>

            <div className="code-panel new-code">
              <div className="panel-header">After (Proposed Changes)</div>
              <div className="code-lines">
                {diffLines.map((line, idx) => (
                  <div
                    key={`new-${idx}`}
                    className={`code-line ${line.status === 'added' ? 'line-added' : ''} ${line.status === 'modified' ? 'line-modified' : ''}`}
                  >
                    <span className="line-number">{line.newLine ? line.lineNumber : ''}</span>
                    <span className="line-marker">
                      {line.status === 'added' ? '+' : line.status === 'modified' ? '~' : ' '}
                    </span>
                    <pre className="line-content">{line.newLine}</pre>
                  </div>
                ))}
              </div>
            </div>
          </div>
        ) : (
          <div className="unified-view">
            <div className="code-lines">
              {diffLines.map((line, idx) => (
                <div
                  key={`unified-${idx}`}
                  className={`code-line ${line.status === 'removed' ? 'line-removed' : ''} ${line.status === 'added' ? 'line-added' : ''} ${line.status === 'modified' ? 'line-modified' : ''}`}
                >
                  <span className="line-number">{line.lineNumber}</span>
                  <span className="line-marker">
                    {line.status === 'removed' ? '-' : line.status === 'added' ? '+' : line.status === 'modified' ? '~' : ' '}
                  </span>
                  <pre className="line-content">
                    {line.status === 'removed' ? line.oldLine : line.newLine}
                  </pre>
                </div>
              ))}
            </div>
          </div>
        )}
      </div>

      {changes && changes.length > 0 && (
        <div className="changes-description">
          <h4>Changes Summary:</h4>
          <ul>
            {changes.map((change, idx) => (
              <li key={idx} className={`change-item change-${change.type}`}>
                <span className="change-type">{change.type}</span>
                {change.description && <span className="change-desc">: {change.description}</span>}
                {change.lineNumber && <span className="change-line"> (line {change.lineNumber})</span>}
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
};

export default CodeDiffViewer;
