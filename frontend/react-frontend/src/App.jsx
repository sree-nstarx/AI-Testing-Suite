import { useState } from 'react'
import { BrowserRouter as Router } from 'react-router-dom'
import { ToastContainer } from 'react-toastify'
import 'react-toastify/dist/ReactToastify.css'
import Header from './components/Header'
import Sidebar from './components/Sidebar'
import TabContent from './components/TabContent'
import ClaudeChat from './components/ClaudeChat'
import './styles/App.css'

function App() {
  const [activeTab, setActiveTab] = useState('input')
  const [config, setConfig] = useState({
    testType: 'smoke', // NEW: smoke or regression
    aiProvider: 'claude',
    apiKey: '',
    ollamaModel: 'qwen2.5-coder:7b', // NEW: Ollama model selection
    browser: 'Chrome',
    headless: false,
    implicitWait: 10,
    captureScreenshots: true,
    highlightElements: true,
    autoExecute: true
  })

  const [testCases, setTestCases] = useState([])
  const [generatedFiles, setGeneratedFiles] = useState([])
  const [executionResults, setExecutionResults] = useState([])

  return (
    <Router>
      <div className="app">
      <ToastContainer
          position="top-right"
          autoClose={3000}
          hideProgressBar={false}
          newestOnTop
          closeOnClick
          rtl={false}
          pauseOnFocusLoss
          draggable
          pauseOnHover
          theme="light"
        />

        <Header />

        <div className="app-container">
          <Sidebar
            config={config}
            setConfig={setConfig}
          />

          <main className="main-content">
            <TabContent
              activeTab={activeTab}
              setActiveTab={setActiveTab}
              config={config}
              testCases={testCases}
              setTestCases={setTestCases}
              generatedFiles={generatedFiles}
              setGeneratedFiles={setGeneratedFiles}
              executionResults={executionResults}
              setExecutionResults={setExecutionResults}
            />
          </main>
        </div>

        {/* Claude Chat Component - Fixed position */}
        <ClaudeChat />
      </div>
    </Router>
  )
}

export default App
