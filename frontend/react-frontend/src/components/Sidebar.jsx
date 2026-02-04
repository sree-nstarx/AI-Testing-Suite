import { useState, useEffect } from 'react'
import { motion } from 'framer-motion'
import {
  FaCog,
  FaRobot,
  FaChrome,
  FaCamera,
  FaRocket,
  FaSave,
  FaChevronLeft,
  FaChevronRight,
  FaFire,
  FaSync,
  FaCheckCircle,
  FaTimesCircle
} from 'react-icons/fa'
import { toast } from 'react-toastify'
import axios from 'axios'
import '../styles/Sidebar.css'

const Sidebar = ({ config, setConfig }) => {
  const [isCollapsed, setIsCollapsed] = useState(false)
  const [ollamaStatus, setOllamaStatus] = useState({ running: false, loading: true })
  const [ollamaModels, setOllamaModels] = useState([])
  const [loadingModels, setLoadingModels] = useState(false)

  // Fetch Ollama status on mount and when AI provider changes
  useEffect(() => {
    if (config.aiProvider === 'ollama') {
      checkOllamaStatus()
      fetchOllamaModels()
    }
  }, [config.aiProvider])

  const checkOllamaStatus = async () => {
    try {
      const response = await axios.get('/api/ollama/status')
      setOllamaStatus({ running: response.data.running, loading: false })
      if (!response.data.running) {
        toast.warning('Ollama server is not running. Start with: ollama serve', {
          icon: '⚠️'
        })
      }
    } catch (error) {
      setOllamaStatus({ running: false, loading: false })
    }
  }

  const fetchOllamaModels = async () => {
    setLoadingModels(true)
    try {
      const response = await axios.get('/api/ollama/models')
      if (response.data.success) {
        setOllamaModels(response.data.models)
        if (response.data.models.length === 0) {
          toast.info('No Ollama models installed. Install with: ollama pull qwen2.5-coder:7b', {
            icon: 'ℹ️'
          })
        }
      } else {
        setOllamaModels([])
      }
    } catch (error) {
      console.error('Error fetching Ollama models:', error)
      setOllamaModels([])
    } finally {
      setLoadingModels(false)
    }
  }

  const handleSaveConfig = () => {
    // Save configuration to localStorage or backend
    localStorage.setItem('aiTestingSuiteConfig', JSON.stringify(config))
    toast.success('Configuration saved successfully!', {
      icon: '✅'
    })
  }

  const handleConfigChange = (key, value) => {
    setConfig(prev => ({ ...prev, [key]: value }))
  }

  return (
    <motion.aside
      className={`sidebar ${isCollapsed ? 'collapsed' : ''}`}
      initial={{ x: -300, opacity: 0 }}
      animate={{ x: 0, opacity: 1 }}
      transition={{ duration: 0.5 }}
    >
      <button
        className="sidebar-toggle"
        onClick={() => setIsCollapsed(!isCollapsed)}
        title={isCollapsed ? 'Expand' : 'Collapse'}
      >
        {isCollapsed ? <FaChevronRight /> : <FaChevronLeft />}
      </button>

      <div className="sidebar-content">
        <div className="sidebar-header">
          <FaCog className="sidebar-icon" />
          {!isCollapsed && <h2>Configuration</h2>}
        </div>

        {!isCollapsed && (
          <>
            {/* Test Type Section - NEW */}
            <div className="config-section">
              <div className="section-header">
                <FaFire />
                <h3>Test Type</h3>
              </div>

              <div className="form-group">
                <label>Select Test Type</label>
                <select
                  value={config.testType || 'smoke'}
                  onChange={(e) => handleConfigChange('testType', e.target.value)}
                  className="form-control"
                >
                  <option value="smoke">Smoke Testing (Quick)</option>
                  <option value="regression">Regression Testing (Comprehensive)</option>
                </select>
                <small className="help-text">
                  {config.testType === 'smoke'
                    ? 'Smoke: 10-20 critical tests, 15-30 minutes'
                    : 'Regression: 50-200+ tests, 1-4 hours'}
                </small>
              </div>
            </div>

            {/* AI Provider Section */}
            <div className="config-section">
              <div className="section-header">
                <FaRobot />
                <h3>AI Provider</h3>
              </div>

              <div className="form-group">
                <label>Select Provider</label>
                <select
                  value={config.aiProvider}
                  onChange={(e) => handleConfigChange('aiProvider', e.target.value)}
                  className="form-control"
                >
                  <option value="claude">Claude (Recommended)</option>
                  <option value="gemini">Google Gemini</option>
                  <option value="openai">OpenAI GPT-4</option>
                  <option value="ollama">🦙 Ollama (Local & Free)</option>
                </select>
                <small className="help-text">
                  {config.aiProvider === 'ollama'
                    ? 'Ollama: Local AI models, no API key needed'
                    : 'Claude recommended for best XPath quality'}
                </small>
              </div>

              {/* Ollama Status Indicator */}
              {config.aiProvider === 'ollama' && (
                <div className="form-group">
                  <div className="ollama-status">
                    {ollamaStatus.loading ? (
                      <span className="status-badge loading">
                        <FaSync className="spin" /> Checking...
                      </span>
                    ) : ollamaStatus.running ? (
                      <span className="status-badge success">
                        <FaCheckCircle /> Ollama Running
                      </span>
                    ) : (
                      <span className="status-badge error">
                        <FaTimesCircle /> Ollama Offline
                      </span>
                    )}
                    <button
                      className="btn btn-sm btn-secondary"
                      onClick={checkOllamaStatus}
                      style={{ marginLeft: '8px' }}
                    >
                      <FaSync /> Refresh
                    </button>
                  </div>
                </div>
              )}

              {/* Ollama Model Selection */}
              {config.aiProvider === 'ollama' && ollamaStatus.running && (
                <div className="form-group">
                  <label>Ollama Model</label>
                  <select
                    value={config.ollamaModel || 'qwen2.5-coder:7b'}
                    onChange={(e) => handleConfigChange('ollamaModel', e.target.value)}
                    className="form-control"
                    disabled={loadingModels}
                  >
                    {loadingModels ? (
                      <option>Loading models...</option>
                    ) : ollamaModels.length > 0 ? (
                      ollamaModels.map(model => (
                        <option key={model} value={model}>{model}</option>
                      ))
                    ) : (
                      <option value="">No models installed</option>
                    )}
                  </select>
                  <small className="help-text">
                    {ollamaModels.length} model{ollamaModels.length !== 1 ? 's' : ''} available
                    <br />
                    Recommended: qwen2.5-coder:7b, phi3.5:latest, codellama:7b-code
                  </small>
                </div>
              )}

              {/* API Key - Only for cloud providers */}
              {config.aiProvider !== 'ollama' && (
                <div className="form-group">
                  <label>API Key</label>
                  <input
                    type="password"
                    value={config.apiKey}
                    onChange={(e) => handleConfigChange('apiKey', e.target.value)}
                    placeholder="Enter your API key"
                    className="form-control"
                  />
                </div>
              )}
            </div>

            {/* Browser Settings Section */}
            <div className="config-section">
              <div className="section-header">
                <FaChrome />
                <h3>Browser Settings</h3>
              </div>

              <div className="form-group">
                <label>Browser</label>
                <select
                  value={config.browser}
                  onChange={(e) => handleConfigChange('browser', e.target.value)}
                  className="form-control"
                >
                  <option value="Chrome">Chrome</option>
                  <option value="Firefox">Firefox</option>
                  <option value="Edge">Edge</option>
                </select>
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    checked={config.headless}
                    onChange={(e) => handleConfigChange('headless', e.target.checked)}
                  />
                  <span>Headless Mode</span>
                </label>
              </div>

              <div className="form-group">
                <label>Implicit Wait (seconds)</label>
                <input
                  type="range"
                  min="1"
                  max="30"
                  value={config.implicitWait}
                  onChange={(e) => handleConfigChange('implicitWait', parseInt(e.target.value))}
                  className="form-range"
                />
                <span className="range-value">{config.implicitWait}s</span>
              </div>
            </div>

            {/* Screenshot Settings Section */}
            <div className="config-section">
              <div className="section-header">
                <FaCamera />
                <h3>Screenshots</h3>
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    checked={config.captureScreenshots}
                    onChange={(e) => handleConfigChange('captureScreenshots', e.target.checked)}
                    style={{ marginRight: '8px' }}
                  />
                  <span>Capture Screenshots</span>
                </label>
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    checked={config.highlightElements}
                    onChange={(e) => handleConfigChange('highlightElements', e.target.checked)}
                    style={{ marginRight: '8px' }}
                  />
                  <span>Highlight Elements</span>
                </label>
              </div>
            </div>

            {/* Auto-Execution Section */}
            <div className="config-section">
              <div className="section-header">
                <FaRocket />
                <h3>Auto-Execution</h3>
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    checked={config.autoExecute}
                    onChange={(e) => handleConfigChange('autoExecute', e.target.checked)}
                    style={{ marginRight: '8px' }}
                  />
                  <span>Auto-Execute After Generation</span>
                </label>
                <small className="help-text">
                  Automatically build and run tests after generation
                </small>
              </div>

              <div className="info-box">
                <h4>Auto-Execution Flow:</h4>
                <ol>
                  <li>Generate test cases</li>
                  <li>Build .NET project</li>
                  <li>Run tests automatically</li>
                  <li>View results</li>
                </ol>
              </div>
            </div>

            {/* Save Button */}
            <button
              className="btn btn-primary save-btn"
              onClick={handleSaveConfig}
            >
              <FaSave />
              Save Configuration
            </button>
          </>
        )}
      </div>
    </motion.aside>
  )
}

export default Sidebar
