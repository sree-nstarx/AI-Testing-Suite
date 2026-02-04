import { useState, useEffect } from 'react'
import { motion } from 'framer-motion'
import { FaCode, FaDownload, FaPlay, FaSpinner, FaCheckCircle, FaInfoCircle, FaSync, FaChartBar, FaExclamationTriangle, FaFilter } from 'react-icons/fa'
import { toast } from 'react-toastify'
import { Prism as SyntaxHighlighter } from 'react-syntax-highlighter'
import { vscDarkPlus } from 'react-syntax-highlighter/dist/esm/styles/prism'
import axios from 'axios'
import CodeDiffViewer from '../CodeDiffViewer'
import '../../styles/GeneratedTestsTab.css'

const GeneratedTestsTab = ({ generatedFiles, setExecutionResults, autoExecute, onViewReports }) => {
  const [selectedFile, setSelectedFile] = useState(null)
  const [fileContent, setFileContent] = useState('')
  const [executing, setExecuting] = useState(false)
  const [runningTests, setRunningTests] = useState(new Set())
  const [availableFiles, setAvailableFiles] = useState([])
  const [loading, setLoading] = useState(false)
  const [pendingChanges, setPendingChanges] = useState(null)
  const [showDiff, setShowDiff] = useState(false)

  // NEW: Test type filter
  const [testTypeFilter, setTestTypeFilter] = useState('all') // 'all', 'smoke', 'regression'
  const [organizedTests, setOrganizedTests] = useState({ smoke_tests: [], regression_tests: [] })

  // Load available test files from backend
  useEffect(() => {
    loadAvailableFiles()
  }, [])

  const loadAvailableFiles = async () => {
    setLoading(true)
    try {
      // Try new organized endpoint first
      const response = await axios.get('/api/test-cases/by-type')
      setOrganizedTests({
        smoke_tests: response.data.smoke_tests || [],
        regression_tests: response.data.regression_tests || []
      })

      // Combine for backward compatibility
      const allFiles = [
        ...(response.data.smoke_tests || []),
        ...(response.data.regression_tests || [])
      ]
      setAvailableFiles(allFiles)
    } catch (error) {
      console.error('Error loading organized tests, falling back to legacy endpoint:', error)
      // Fallback to legacy endpoint
      try {
        const response = await axios.get('/api/files/generated')
        setAvailableFiles(response.data.files || [])
      } catch (fallbackError) {
        console.error('Error loading files:', fallbackError)
      }
    } finally {
      setLoading(false)
    }
  }

  // Combine generated files with available files and filter by type
  const allFiles = (() => {
    try {
      const generated = Array.isArray(generatedFiles) ? generatedFiles : []
      const available = Array.isArray(availableFiles) ? availableFiles : []

      // Helper to normalize name (remove .cs extension for comparison)
      const normalizeName = (name) => name ? name.replace(/\.cs$/i, '') : ''

      let combined = [...generated, ...available.filter(
        af => af && !generated.some(gf => gf && normalizeName(gf.name) === normalizeName(af.name))
      )]

      // Apply test type filter
      if (testTypeFilter === 'smoke') {
        combined = combined.filter(f =>
          f.test_type === 'smoke' || f.test_type === 'smoke_tests' ||
          organizedTests.smoke_tests.some(st => st.name === f.name || st.name === f.testName)
        )
      } else if (testTypeFilter === 'regression') {
        combined = combined.filter(f =>
          f.test_type === 'regression' || f.test_type === 'regression_tests' ||
          organizedTests.regression_tests.some(rt => rt.name === f.name || rt.name === f.testName)
        )
      }

      return combined
    } catch (error) {
      console.error('Error combining files:', error)
      return []
    }
  })()

  const handleViewFile = async (file) => {
    setSelectedFile(file)
    try {
      // Read file content from backend
      const response = await axios.get(`/api/files/content?path=${encodeURIComponent(file.path)}`)
      setFileContent(response.data.content)
    } catch (error) {
      // Fallback: show file info
      setFileContent(`// File: ${file.name}\n// Path: ${file.path}\n// Generated: ${file.timestamp}`)
    }
  }

  const handleDownload = (file) => {
    const element = document.createElement('a')
    const fileBlob = new Blob([fileContent], { type: 'text/plain' })
    element.href = URL.createObjectURL(fileBlob)
    element.download = file.name
    document.body.appendChild(element)
    element.click()
    document.body.removeChild(element)
    toast.success(`Downloaded ${file.name}`)
  }

  const handleBuildAndRunSingle = async (file, event) => {
    event.stopPropagation() // Prevent file selection when clicking run button

    const testName = file.testName || file.name.replace('.cs', '')

    setRunningTests(prev => new Set(prev).add(testName))

    try {
      toast.info(`🔨 Building and running ${testName}...`)

      const response = await axios.post(`/api/build-and-run/${testName}`)

      if (response.data.success) {
        toast.success(`✅ Test ${testName} PASSED!`)

        setExecutionResults(prev => [...prev, {
          success: true,
          test_name: testName,
          build_output: response.data.build_output,
          test_output: response.data.test_output,
          results: response.data.results,
          timestamp: new Date().toISOString()
        }])
      } else {
        const stage = response.data.stage
        if (stage === 'build') {
          toast.error(`❌ Build failed for ${testName}`)
        } else {
          toast.error(`❌ Test ${testName} FAILED`)
        }

        setExecutionResults(prev => [...prev, {
          success: false,
          test_name: testName,
          build_output: response.data.build_output,
          test_output: response.data.test_output,
          results: response.data.results,
          timestamp: new Date().toISOString()
        }])
      }
    } catch (error) {
      console.error('Execution error:', error)
      toast.error(`❌ Execution failed: ${error.response?.data?.detail || error.message}`)

      setExecutionResults(prev => [...prev, {
        success: false,
        test_name: testName,
        build_error: error.message,
        timestamp: new Date().toISOString()
      }])
    } finally {
      setRunningTests(prev => {
        const newSet = new Set(prev)
        newSet.delete(testName)
        return newSet
      })
    }
  }

  const handleBuildAndRun = async () => {
    if (!allFiles || allFiles.length === 0) {
      toast.warning('No test files to execute!')
      return
    }

    setExecuting(true)

    try {
      // Step 1: Build the project
      toast.info('🔨 Building .NET project...')

      const buildResponse = await axios.post('/api/build')

      if (!buildResponse.data.success) {
        toast.error('❌ Build failed! Check console for details.')
        console.error('Build output:', buildResponse.data.output)

        // Pass build failure to execution results
        setExecutionResults(prev => [...prev, {
          success: false,
          build_error: buildResponse.data.output,
          tests_run: 0,
          tests_passed: 0,
          tests_failed: 0,
          results: [],
          timestamp: new Date().toISOString()
        }])
        setExecuting(false)
        return
      }

      toast.success('✅ Build successful! Running tests...')

      // Step 2: Execute all tests
      const testNames = allFiles.map(f => f.testName || f.name.replace('.cs', ''))

      const response = await axios.post('/api/execute', {
        testNames
      })

      if (response.data.success) {
        const results = response.data.results
        const passed = results.tests_passed
        const total = results.tests_run

        setExecutionResults(prev => [...prev, {
          ...results,
          timestamp: new Date().toISOString()
        }])

        if (passed === total) {
          toast.success(`✅ All ${total} tests PASSED!`)
        } else {
          toast.warning(`⚠️ ${passed}/${total} tests passed, ${results.tests_failed} failed`)
        }
      } else {
        toast.error('❌ Test execution failed')
        setExecutionResults(prev => [...prev, response.data.results])
      }
    } catch (error) {
      console.error('Execution error:', error)
      toast.error(`❌ Execution failed: ${error.response?.data?.detail || error.message}`)

      // Pass error to execution results
      setExecutionResults(prev => [...prev, {
        success: false,
        build_error: error.message,
        tests_run: 0,
        tests_passed: 0,
        tests_failed: 0,
        results: [],
        timestamp: new Date().toISOString()
      }])
    } finally {
      setExecuting(false)
    }
  }

  return (
    <div className="generated-tests-tab">
      <div className="tab-header">
        <div>
          <h2 className="tab-title">
            <FaCode />
            Generated Test Cases
          </h2>
          <p className="tab-subtitle">
            {allFiles.length} test file(s) available
            {testTypeFilter !== 'all' && ` (${testTypeFilter === 'smoke' ? 'Smoke Tests' : 'Regression Tests'})`}
          </p>
        </div>

        <div className="header-actions">
          {/* Test Type Filter Dropdown */}
          <select
            className="test-type-filter"
            value={testTypeFilter}
            onChange={(e) => setTestTypeFilter(e.target.value)}
            style={{
              padding: '8px 12px',
              marginRight: '10px',
              borderRadius: '8px',
              border: '1px solid #3d4f7c',
              background: '#1e293b',
              color: '#fff',
              cursor: 'pointer',
              fontSize: '0.9rem'
            }}
          >
            <option value="all">All Tests ({availableFiles.length})</option>
            <option value="smoke">Smoke Tests ({organizedTests.smoke_tests.length})</option>
            <option value="regression">Regression Tests ({organizedTests.regression_tests.length})</option>
          </select>

          {allFiles.length > 0 && (
            <>
              <button
                className="btn btn-secondary"
                onClick={loadAvailableFiles}
                disabled={loading}
                style={{ marginRight: '10px' }}
              >
                {loading ? <FaSpinner className="spinner-icon" /> : <FaSync />}
                Refresh
              </button>
              <button
                className="btn btn-primary"
                onClick={handleBuildAndRun}
                disabled={executing}
              >
                {executing ? <FaSpinner className="spinner-icon" /> : <FaPlay />}
                Build & Run All
              </button>
            </>
          )}
        </div>
      </div>

      {autoExecute && generatedFiles.length > 0 && (
        <div className="info-banner">
          <FaInfoCircle />
          <span>Auto-execution is enabled. Tests run automatically after generation.</span>
        </div>
      )}

      {allFiles.length === 0 ? (
        <div className="empty-state">
          <FaCode size={64} />
          <h3>No test cases found</h3>
          <p>Use the Input tab to create test cases or click Refresh to reload</p>
        </div>
      ) : (
        <div className="tests-grid">
          {/* File List */}
          <div className="file-list">
            <h3>Test Files</h3>
            {allFiles.map((file, index) => {
              const testName = file.testName || file.name.replace('.cs', '')
              const isRunning = runningTests.has(testName)

              return (
                <motion.div
                  key={index}
                  className={`file-item ${selectedFile === file ? 'active' : ''}`}
                  onClick={() => handleViewFile(file)}
                  initial={{ opacity: 0, x: -20 }}
                  animate={{ opacity: 1, x: 0 }}
                  transition={{ delay: index * 0.1 }}
                  whileHover={{ scale: 1.02 }}
                >
                  <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'flex-start', width: '100%' }}>
                    {/* Icons row - Code, Reports, Run */}
                    <div style={{ display: 'flex', gap: '10px', marginBottom: '8px', alignItems: 'center' }}>
                      <div className="file-icon" style={{ display: 'flex', alignItems: 'center' }}>
                        <FaCode />
                      </div>

                      <button
                        className="btn btn-sm btn-secondary"
                        onClick={(e) => {
                          e.stopPropagation()
                          if (onViewReports) {
                            onViewReports(testName)
                          }
                        }}
                        title="View test reports"
                      >
                        <FaChartBar />
                      </button>

                      <button
                        className="btn btn-sm btn-primary"
                        onClick={(e) => handleBuildAndRunSingle(file, e)}
                        disabled={isRunning}
                      >
                        {isRunning ? <FaSpinner className="spinner-icon" /> : <FaPlay />}
                        Run
                      </button>
                    </div>

                    <div className="file-info" style={{ textAlign: 'left' }}>
                      <h4>{testName}</h4>
                      {/* Test type badge */}
                      {file.test_type && (
                        <span
                          style={{
                            display: 'inline-block',
                            padding: '2px 8px',
                            marginTop: '4px',
                            borderRadius: '12px',
                            fontSize: '0.7rem',
                            fontWeight: '600',
                            background: file.test_type === 'smoke' || file.test_type === 'smoke_tests'
                              ? 'rgba(34, 197, 94, 0.2)'
                              : 'rgba(59, 130, 246, 0.2)',
                            color: file.test_type === 'smoke' || file.test_type === 'smoke_tests'
                              ? '#22c55e'
                              : '#3b82f6'
                          }}
                        >
                          {file.test_type === 'smoke' || file.test_type === 'smoke_tests' ? 'SMOKE' : 'REGRESSION'}
                        </span>
                      )}
                      {/* Execution status badges */}
                      {file.log_count > 0 && (
                        <span
                          style={{
                            display: 'inline-block',
                            padding: '2px 8px',
                            marginLeft: '6px',
                            marginTop: '4px',
                            borderRadius: '12px',
                            fontSize: '0.7rem',
                            background: 'rgba(168, 85, 247, 0.2)',
                            color: '#a855f7'
                          }}
                        >
                          {file.log_count} LOG{file.log_count > 1 ? 'S' : ''}
                        </span>
                      )}
                      {file.screenshot_count > 0 && (
                        <span
                          style={{
                            display: 'inline-block',
                            padding: '2px 8px',
                            marginLeft: '6px',
                            marginTop: '4px',
                            borderRadius: '12px',
                            fontSize: '0.7rem',
                            background: 'rgba(251, 191, 36, 0.2)',
                            color: '#fbbf24'
                          }}
                        >
                          {file.screenshot_count} IMG{file.screenshot_count > 1 ? 'S' : ''}
                        </span>
                      )}
                      {/* Execution time badge */}
                      {file.execution_time_seconds && (
                        <span
                          style={{
                            display: 'inline-block',
                            padding: '2px 8px',
                            marginLeft: '6px',
                            marginTop: '4px',
                            borderRadius: '12px',
                            fontSize: '0.7rem',
                            background: 'rgba(34, 211, 238, 0.2)',
                            color: '#22d3ee'
                          }}
                        >
                          ⏱️ {file.execution_time_seconds < 60
                            ? `${file.execution_time_seconds.toFixed(1)}s`
                            : `${Math.floor(file.execution_time_seconds / 60)}m ${Math.floor(file.execution_time_seconds % 60)}s`}
                        </span>
                      )}
                    </div>
                  </div>

                  <FaCheckCircle className="check-icon" />
                </motion.div>
              )
            })}
          </div>

          {/* Code Viewer */}
          <div className="code-viewer">
            {selectedFile ? (
              <>
                <div className="viewer-header">
                  <div className="file-title">
                    <FaCode />
                    <span>{selectedFile.testName || selectedFile.name.replace('.cs', '')} ({selectedFile.name})</span>
                  </div>
                  <button
                    className="btn btn-secondary"
                    onClick={() => handleDownload(selectedFile)}
                  >
                    <FaDownload />
                    Download
                  </button>
                </div>

                <div className="code-content">
                  <SyntaxHighlighter
                    language="csharp"
                    style={vscDarkPlus}
                    showLineNumbers
                    wrapLines
                    customStyle={{
                      margin: 0,
                      borderRadius: '0 0 12px 12px',
                      fontSize: '0.9rem'
                    }}
                  >
                    {fileContent}
                  </SyntaxHighlighter>
                </div>
              </>
            ) : (
              <div className="viewer-empty">
                <FaCode size={48} />
                <p>Select a file to view its contents</p>
              </div>
            )}
          </div>
        </div>
      )}
    </div>
  )
}

export default GeneratedTestsTab
