import { motion } from 'framer-motion'
import { FaBook, FaRocket, FaCode, FaCog, FaQuestionCircle } from 'react-icons/fa'
import '../../styles/DocumentationTab.css'

const DocumentationTab = () => {
  return (
    <div className="documentation-tab">
      <motion.div
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
      >
        <h2 className="tab-title">
          <FaBook />
          Documentation
        </h2>

        <div className="doc-grid">
          {/* Features Section */}
          <div className="doc-card">
            <div className="doc-icon features">
              <FaRocket />
            </div>
            <h3>Features</h3>
            <ul>
              <li>AI-powered element detection using Gemini/Claude/OpenAI</li>
              <li>Automatic screenshot capture with element highlighting</li>
              <li>Intelligent XPath and CSS selector generation</li>
              <li>.NET C# test case generation (NUnit framework)</li>
              <li>HTML reports and execution logs</li>
              <li>Support for CSV, JSON, and plain text input</li>
              <li>Auto-execution of tests after generation</li>
            </ul>
          </div>

          {/* Workflow Section */}
          <div className="doc-card">
            <div className="doc-icon workflow">
              <FaCog />
            </div>
            <h3>Workflow</h3>
            <ol>
              <li><strong>Configure:</strong> Set AI provider and API key in sidebar</li>
              <li><strong>Input:</strong> Provide test cases via plain text, CSV, or JSON</li>
              <li><strong>Generate:</strong> AI analyzes the application and generates test cases</li>
              <li><strong>Review:</strong> View generated .NET test files with syntax highlighting</li>
              <li><strong>Execute:</strong> Run tests automatically or manually</li>
              <li><strong>Analyze:</strong> View results, logs, and screenshots</li>
            </ol>
          </div>

          {/* Input Formats Section */}
          <div className="doc-card full-width">
            <div className="doc-icon input">
              <FaCode />
            </div>
            <h3>Input Formats</h3>

            <div className="format-grid">
              <div className="format-item">
                <h4>Plain Text</h4>
                <p>Describe your test in natural language:</p>
                <div className="code-example">
                  <pre>{`URL: https://example.com
Test Name: Login Test
Instructions:
1. Navigate to login page
2. Enter username "testuser"
3. Enter password "password123"
4. Click login button
5. Verify dashboard is displayed`}</pre>
                </div>
              </div>

              <div className="format-item">
                <h4>CSV Format</h4>
                <p>Upload CSV with the following columns:</p>
                <div className="code-example">
                  <pre>{`S.No | Test Case Description | Pre conditions | Test case Steps | Expected Results`}</pre>
                </div>
              </div>

              <div className="format-item">
                <h4>JSON Format</h4>
                <p>Upload JSON file with test cases:</p>
                <div className="code-example">
                  <pre>{`{
  "test_cases": [{
    "id": 1,
    "name": "Login Test",
    "preconditions": "Navigate to app",
    "steps": ["Enter username", "Click login"],
    "expected_result": "User logged in"
  }]
}`}</pre>
                </div>
              </div>
            </div>
          </div>

          {/* API Keys Section */}
          <div className="doc-card">
            <div className="doc-icon api">
              <FaQuestionCircle />
            </div>
            <h3>Getting API Keys</h3>
            <ul className="api-list">
              <li>
                <strong>Gemini:</strong>
                <a href="https://makersuite.google.com/app/apikey" target="_blank" rel="noopener noreferrer">
                  Get from Google AI Studio
                </a>
              </li>
              <li>
                <strong>Claude:</strong>
                <a href="https://console.anthropic.com/" target="_blank" rel="noopener noreferrer">
                  Get from Anthropic Console
                </a>
              </li>
              <li>
                <strong>OpenAI:</strong>
                <a href="https://platform.openai.com/api-keys" target="_blank" rel="noopener noreferrer">
                  Get from OpenAI Platform
                </a>
              </li>
            </ul>
          </div>

          {/* Troubleshooting Section */}
          <div className="doc-card">
            <div className="doc-icon troubleshoot">
              <FaQuestionCircle />
            </div>
            <h3>Troubleshooting</h3>
            <dl>
              <dt>API Key Error:</dt>
              <dd>Ensure API key is correctly set in sidebar configuration</dd>

              <dt>Element Not Found:</dt>
              <dd>AI generates multiple locator strategies. Increase implicit wait time in settings</dd>

              <dt>Screenshot Capture Fails:</dt>
              <dd>Ensure Chrome/ChromeDriver is installed. Try disabling headless mode</dd>

              <dt>Generated Test Won't Compile:</dt>
              <dd>Ensure all NuGet packages are installed. Copy BaseTest.cs and TestLogger.cs to your project</dd>
            </dl>
          </div>
        </div>

        {/* Quick Tips */}
        <div className="tips-section">
          <h3>💡 Quick Tips</h3>
          <div className="tips-grid">
            <div className="tip-card">
              <h4>Best AI Provider</h4>
              <p>Claude is recommended for best XPath quality and reliability</p>
            </div>
            <div className="tip-card">
              <h4>Auto-Execution</h4>
              <p>Enable auto-execution in sidebar to automatically run tests after generation</p>
            </div>
            <div className="tip-card">
              <h4>Headless Mode</h4>
              <p>Disable headless mode if you want to see the browser during test generation</p>
            </div>
            <div className="tip-card">
              <h4>Screenshots</h4>
              <p>Enable element highlighting to see exactly which elements AI detected</p>
            </div>
          </div>
        </div>
      </motion.div>
    </div>
  )
}

export default DocumentationTab
