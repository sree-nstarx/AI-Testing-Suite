import { useState, useEffect } from 'react'
import { motion } from 'framer-motion'
import { FaCamera, FaFileAlt, FaChartBar, FaImage, FaExternalLinkAlt, FaSync, FaTimes, FaChevronDown } from 'react-icons/fa'
import axios from 'axios'
import '../../styles/ReportsTab.css'

const ReportsTab = ({ filterTestName = null }) => {
  const [screenshots, setScreenshots] = useState([])
  const [screenshotsByTest, setScreenshotsByTest] = useState({})
  const [logs, setLogs] = useState([])
  const [selectedImage, setSelectedImage] = useState(null)
  const [selectedLog, setSelectedLog] = useState(null)
  const [logContent, setLogContent] = useState('')
  const [loading, setLoading] = useState(true)
  const [expandedTests, setExpandedTests] = useState({})

  // Organized test cases
  const [smokeTests, setSmokeTests] = useState([])
  const [regressionTests, setRegressionTests] = useState([])
  const [selectedTestType, setSelectedTestType] = useState('all') // 'all', 'smoke', 'regression'
  const [selectedTestCase, setSelectedTestCase] = useState('')

  useEffect(() => {
    loadTestCases()
  }, [])

  useEffect(() => {
    loadReports()
    const interval = setInterval(loadReports, 10000)
    return () => clearInterval(interval)
  }, [filterTestName, selectedTestCase, selectedTestType])

  const loadTestCases = async () => {
    try {
      const response = await axios.get('/api/test-cases/organized')
      const data = response.data
      setSmokeTests(data.smoke_tests || [])
      setRegressionTests(data.regression_tests || [])
    } catch (error) {
      console.error('Error loading test cases:', error)
    }
  }

  const loadReports = async () => {
    try {
      const params = selectedTestCase ? { test_case: selectedTestCase } : {}
      const [screenshotsRes, logsRes] = await Promise.all([
        axios.get('/api/files/screenshots', { params }),
        axios.get('/api/files/logs', { params })
      ])

      let allScreenshots = screenshotsRes.data.screenshots || []
      let groupedScreenshots = screenshotsRes.data.screenshotsByTest || {}
      let allLogs = logsRes.data.logs || []

      // Filter by test type
      if (selectedTestType === 'smoke') {
        const smokeTestNames = smokeTests.map(t => t.name)
        allLogs = allLogs.filter(l => {
          // Match by exact test case name or if filename/testCase contains the test name
          return smokeTestNames.some(name =>
            l.testCase === name ||
            l.name.includes(name) ||
            l.testCase?.includes(name)
          )
        })
        allScreenshots = allScreenshots.filter(s => {
          return smokeTestNames.some(name =>
            s.testCase === name ||
            s.name.includes(name) ||
            s.testCase?.includes(name)
          )
        })
      } else if (selectedTestType === 'regression') {
        const regressionTestNames = regressionTests.map(t => t.name)
        allLogs = allLogs.filter(l => {
          // Match by exact test case name, filename contains test name, or testCase starts with 'Reg'
          return regressionTestNames.some(name =>
            l.testCase === name ||
            l.name.includes(name) ||
            l.testCase?.includes(name)
          ) || l.testCase?.startsWith('Reg') || l.testCase?.startsWith('reg')
        })
        allScreenshots = allScreenshots.filter(s => {
          return regressionTestNames.some(name =>
            s.testCase === name ||
            s.name.includes(name) ||
            s.testCase?.includes(name)
          ) || s.testCase?.startsWith('Reg') || s.testCase?.startsWith('reg')
        })
      }

      // Filter by test name if provided
      if (filterTestName) {
        allScreenshots = allScreenshots.filter(s =>
          s.name.toLowerCase().includes(filterTestName.toLowerCase()) ||
          s.testCase?.toLowerCase().includes(filterTestName.toLowerCase())
        )
        allLogs = allLogs.filter(l =>
          l.name.toLowerCase().includes(filterTestName.toLowerCase()) ||
          l.testCase?.toLowerCase().includes(filterTestName.toLowerCase())
        )

        // Filter grouped screenshots
        const filteredGroups = {}
        Object.keys(groupedScreenshots).forEach(testCase => {
          if (testCase.toLowerCase().includes(filterTestName.toLowerCase())) {
            filteredGroups[testCase] = groupedScreenshots[testCase]
          }
        })
        groupedScreenshots = filteredGroups
      }

      setScreenshots(allScreenshots)
      setScreenshotsByTest(groupedScreenshots)
      setLogs(allLogs)

      // Auto-select first log
      if (allLogs.length > 0 && !selectedLog) {
        handleViewLog(allLogs[0])
      }
    } catch (error) {
      console.error('Error loading reports:', error)
    } finally {
      setLoading(false)
    }
  }

  const toggleTestCase = (testCase) => {
    setExpandedTests(prev => ({
      ...prev,
      [testCase]: !prev[testCase]
    }))
  }

  const handleViewLog = async (log) => {
    setSelectedLog(log)
    try {
      const response = await fetch(log.url)
      const htmlContent = await response.text()
      setLogContent(htmlContent)
    } catch (error) {
      console.error('Error loading log:', error)
      setLogContent('<p style="color: red; padding: 20px;">Error loading log content</p>')
    }
  }

  const getCurrentTestList = () => {
    if (selectedTestType === 'smoke') return smokeTests
    if (selectedTestType === 'regression') return regressionTests
    return [...smokeTests, ...regressionTests]
  }

  return (
    <div className="reports-tab">
      <div className="tab-header">
        <h2 className="tab-title">
          <FaChartBar />
          Reports & Logs
          {filterTestName && (
            <span className="filter-badge">
              Filtered: {filterTestName}
            </span>
          )}
        </h2>
        <div className="header-controls">
          {/* Test Type Dropdown */}
          <div className="dropdown-container">
            <label>Test Type:</label>
            <select
              value={selectedTestType}
              onChange={(e) => {
                setSelectedTestType(e.target.value)
                setSelectedTestCase('')
              }}
              className="modern-select"
            >
              <option value="all">All Tests ({smokeTests.length + regressionTests.length})</option>
              <option value="smoke">Smoke Tests ({smokeTests.length})</option>
              <option value="regression">Regression Tests ({regressionTests.length})</option>
            </select>
          </div>

          {/* Specific Test Case Dropdown */}
          <div className="dropdown-container">
            <label>Test Case:</label>
            <select
              value={selectedTestCase}
              onChange={(e) => setSelectedTestCase(e.target.value)}
              className="modern-select"
              disabled={selectedTestType === 'all' && getCurrentTestList().length === 0}
            >
              <option value="">
                {selectedTestType === 'all' ? 'All Test Cases' :
                 selectedTestType === 'smoke' ? 'All Smoke Tests' :
                 'All Regression Tests'}
              </option>
              {getCurrentTestList().map((tc) => (
                <option key={tc.name} value={tc.name}>
                  {tc.name}
                </option>
              ))}
            </select>
          </div>

          <button className="btn btn-secondary" onClick={loadReports}>
            <FaSync />
            Refresh
          </button>
        </div>
      </div>

      {/* Logs Section with Split Panel Layout */}
      <div className="reports-content">
        <motion.div
          className="logs-main-section"
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          transition={{ duration: 0.3 }}
        >
          <div className="section-header-compact">
            <FaFileAlt />
            <h3>Test Execution Logs</h3>
            <span className="badge-count">{logs.length}</span>
          </div>

          {loading ? (
            <div className="loading-container">
              <div className="spinner"></div>
              <p>Loading logs...</p>
            </div>
          ) : (
            <div className="split-panel-layout">
              {/* Left Panel - Logs List */}
              <div className="logs-list-panel">
                {logs.length === 0 ? (
                  <div className="empty-state">
                    <FaFileAlt size={48} />
                    <p>No logs available</p>
                    <p className="hint">Logs will appear here after running tests</p>
                  </div>
                ) : (
                  <div className="logs-scrollable">
                    {logs.map((log, index) => (
                      <motion.div
                        key={index}
                        className={`log-card ${selectedLog?.name === log.name ? 'selected' : ''}`}
                        onClick={() => handleViewLog(log)}
                        initial={{ opacity: 0, x: -20 }}
                        animate={{ opacity: 1, x: 0 }}
                        transition={{ delay: index * 0.03 }}
                        whileHover={{ scale: 1.02, boxShadow: '0 4px 12px rgba(0,0,0,0.1)' }}
                      >
                        <div className="log-card-icon">
                          <FaFileAlt />
                        </div>
                        <div className="log-card-content">
                          <h4 className="log-card-title">
                            {log.testCase && log.testCase !== 'legacy'
                              ? log.testCase
                              : log.name.replace(/_Log.*/, '').replace(/_/g, ' ')}
                          </h4>
                          <p className="log-card-filename">{log.name}</p>
                          <p className="log-card-timestamp">
                            {new Date(log.timestamp).toLocaleString()}
                          </p>
                        </div>
                        <div className="log-card-actions">
                          <a
                            href={log.url}
                            target="_blank"
                            rel="noopener noreferrer"
                            className="log-external-link"
                            onClick={(e) => e.stopPropagation()}
                            title="Open in new tab"
                          >
                            <FaExternalLinkAlt />
                          </a>
                        </div>
                      </motion.div>
                    ))}
                  </div>
                )}
              </div>

              {/* Right Panel - Log Preview */}
              <div className="log-preview-panel">
                {selectedLog ? (
                  <>
                    <div className="preview-header">
                      <div className="preview-title-section">
                        <h4>
                          {selectedLog.testCase && selectedLog.testCase !== 'legacy'
                            ? selectedLog.testCase
                            : selectedLog.name.replace(/_Log.*/, '').replace(/_/g, ' ')}
                        </h4>
                        <p className="preview-subtitle">{selectedLog.name}</p>
                        <p className="preview-timestamp">
                          {new Date(selectedLog.timestamp).toLocaleString()}
                        </p>
                      </div>
                      <a
                        href={selectedLog.url}
                        target="_blank"
                        rel="noopener noreferrer"
                        className="btn btn-primary btn-sm"
                      >
                        <FaExternalLinkAlt />
                        Open in New Tab
                      </a>
                    </div>
                    <div className="preview-content">
                      {logContent ? (
                        <iframe
                          srcDoc={logContent}
                          title={selectedLog.name}
                          className="log-iframe"
                        />
                      ) : (
                        <div className="loading-container">
                          <div className="spinner"></div>
                          <p>Loading log content...</p>
                        </div>
                      )}
                    </div>
                  </>
                ) : (
                  <div className="preview-empty-state">
                    <FaFileAlt size={64} />
                    <p>Select a log to preview</p>
                    <p className="hint">Click on any log from the list to view its contents</p>
                  </div>
                )}
              </div>
            </div>
          )}
        </motion.div>

        {/* Screenshots Section */}
        <motion.div
          className="screenshots-section-compact"
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: 0.2 }}
        >
          <div className="section-header-compact">
            <FaCamera />
            <h3>Screenshots</h3>
            <span className="badge-count">{screenshots.length}</span>
          </div>

          <div className="screenshots-container-compact">
            {loading ? (
              <div className="loading-container">
                <div className="spinner"></div>
                <p>Loading screenshots...</p>
              </div>
            ) : Object.keys(screenshotsByTest).length === 0 ? (
              <div className="empty-state">
                <FaImage size={48} />
                <p>No screenshots available</p>
                <p className="hint">Screenshots will appear here after running tests</p>
              </div>
            ) : (
              Object.keys(screenshotsByTest).map((testCase) => (
                <div key={testCase} className="test-screenshots-group">
                  <div
                    className="test-screenshots-header"
                    onClick={() => toggleTestCase(testCase)}
                  >
                    <FaChevronDown
                      className={`chevron-icon ${expandedTests[testCase] ? 'expanded' : ''}`}
                    />
                    <h4>{testCase}</h4>
                    <span className="screenshot-count-badge">
                      {screenshotsByTest[testCase].length}
                    </span>
                  </div>

                  {expandedTests[testCase] && (
                    <div className="screenshots-grid-compact">
                      {screenshotsByTest[testCase].map((screenshot, index) => (
                        <motion.div
                          key={index}
                          className="screenshot-thumbnail"
                          initial={{ opacity: 0, scale: 0.9 }}
                          animate={{ opacity: 1, scale: 1 }}
                          transition={{ delay: index * 0.03 }}
                          onClick={() => setSelectedImage(screenshot)}
                          whileHover={{ scale: 1.05 }}
                        >
                          <img
                            src={screenshot.url}
                            alt={screenshot.name}
                            onError={(e) => {
                              e.target.src = 'https://via.placeholder.com/300x200?text=Screenshot'
                            }}
                          />
                          <div className="screenshot-overlay">
                            <p>{screenshot.name}</p>
                          </div>
                        </motion.div>
                      ))}
                    </div>
                  )}
                </div>
              ))
            )}
          </div>
        </motion.div>
      </div>

      {/* Image Modal */}
      {selectedImage && (
        <motion.div
          className="image-modal"
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          exit={{ opacity: 0 }}
          onClick={() => setSelectedImage(null)}
        >
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <button className="close-btn" onClick={() => setSelectedImage(null)}>
              <FaTimes />
            </button>
            <img src={selectedImage.url} alt={selectedImage.name} />
            <p className="image-caption">{selectedImage.name}</p>
            <p className="image-timestamp">{new Date(selectedImage.timestamp).toLocaleString()}</p>
          </div>
        </motion.div>
      )}
    </div>
  )
}

export default ReportsTab
