import { motion } from 'framer-motion'
import { FaRocket, FaCheckCircle, FaTimesCircle, FaChartPie, FaClock, FaExclamationTriangle } from 'react-icons/fa'
import { PieChart, Pie, Cell, ResponsiveContainer, Legend, Tooltip } from 'recharts'
import '../../styles/ExecutionResultsTab.css'

const ExecutionResultsTab = ({ executionResults }) => {
  const latestResult = executionResults.length > 0 ? executionResults[executionResults.length - 1] : null

  if (!latestResult) {
    return (
      <div className="execution-results-tab">
        <h2 className="tab-title">
          <FaRocket />
          Test Execution Results
        </h2>

        <div className="empty-state">
          <FaRocket size={64} />
          <h3>No execution results yet</h3>
          <p>Generate and run test cases from the Input tab</p>
        </div>
      </div>
    )
  }

  const testsRun = latestResult.tests_run || 0
  const testsPassed = latestResult.tests_passed || 0
  const testsFailed = latestResult.tests_failed || 0
  const passRate = testsRun > 0 ? ((testsPassed / testsRun) * 100).toFixed(1) : 0

  const chartData = [
    { name: 'Passed', value: testsPassed, color: 'var(--nstarx-green)' },
    { name: 'Failed', value: testsFailed, color: 'var(--error)' }
  ]

  return (
    <div className="execution-results-tab">
      <h2 className="tab-title">
        <FaRocket />
        Test Execution Results
      </h2>

      {/* Summary Metrics */}
      <div className="metrics-grid">
        <motion.div
          className="metric-card"
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: 0.1 }}
        >
          <div className="metric-icon total">
            <FaChartPie />
          </div>
          <div className="metric-content">
            <h3>Total Tests</h3>
            <p className="metric-value">{testsRun}</p>
          </div>
        </motion.div>

        <motion.div
          className="metric-card"
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: 0.2 }}
        >
          <div className="metric-icon passed">
            <FaCheckCircle />
          </div>
          <div className="metric-content">
            <h3>Passed</h3>
            <p className="metric-value success">{testsPassed}</p>
          </div>
        </motion.div>

        <motion.div
          className="metric-card"
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: 0.3 }}
        >
          <div className="metric-icon failed">
            <FaTimesCircle />
          </div>
          <div className="metric-content">
            <h3>Failed</h3>
            <p className="metric-value error">{testsFailed}</p>
          </div>
        </motion.div>

        <motion.div
          className="metric-card"
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: 0.4 }}
        >
          <div className="metric-icon rate">
            <FaClock />
          </div>
          <div className="metric-content">
            <h3>Pass Rate</h3>
            <p className="metric-value">{passRate}%</p>
          </div>
        </motion.div>
      </div>

      {/* Build Status */}
      <div className={`build-status ${latestResult.success ? 'success' : 'failed'}`}>
        {latestResult.success ? (
          <>
            <FaCheckCircle />
            <span>Build successful</span>
          </>
        ) : (
          <>
            <FaTimesCircle />
            <span>Build failed</span>
          </>
        )}
      </div>

      {latestResult.build_error && (
        <div className="error-box">
          <h4>
            <FaExclamationTriangle />
            Build Errors
          </h4>
          <pre>{latestResult.build_error}</pre>
        </div>
      )}

      {/* Chart and Results Grid */}
      <div className="results-grid">
        {/* Pie Chart */}
        {testsRun > 0 && (
          <motion.div
            className="chart-container card"
            initial={{ opacity: 0, scale: 0.9 }}
            animate={{ opacity: 1, scale: 1 }}
            transition={{ delay: 0.5 }}
          >
            <h3>Test Distribution</h3>
            <ResponsiveContainer width="100%" height={300}>
              <PieChart>
                <Pie
                  data={chartData}
                  cx="50%"
                  cy="50%"
                  labelLine={false}
                  label={({ name, percent }) => `${name}: ${(percent * 100).toFixed(0)}%`}
                  outerRadius={100}
                  fill="#8884d8"
                  dataKey="value"
                >
                  {chartData.map((entry, index) => (
                    <Cell key={`cell-${index}`} fill={entry.color} />
                  ))}
                </Pie>
                <Tooltip />
                <Legend />
              </PieChart>
            </ResponsiveContainer>
          </motion.div>
        )}

        {/* Individual Test Results */}
        <div className="test-results-list">
          <h3>Individual Test Results</h3>
          {latestResult.results && latestResult.results.length > 0 ? (
            latestResult.results.map((result, index) => (
              <motion.div
                key={index}
                className={`test-result-item ${result.passed ? 'passed' : 'failed'}`}
                initial={{ opacity: 0, x: -20 }}
                animate={{ opacity: 1, x: 0 }}
                transition={{ delay: 0.6 + index * 0.1 }}
              >
                <div className="result-header">
                  <div className="result-icon">
                    {result.passed ? <FaCheckCircle /> : <FaTimesCircle />}
                  </div>
                  <div className="result-info">
                    <h4>{result.name || 'Unknown Test'}</h4>
                    <p className="result-status">
                      {result.passed ? 'PASSED' : 'FAILED'}
                      {result.duration && ` • ${result.duration}`}
                    </p>
                  </div>
                </div>

                {result.error && (
                  <div className="result-error">
                    <strong>Error:</strong>
                    <pre>{result.error}</pre>
                  </div>
                )}

                {(result.log_path || result.report_path) && (
                  <div className="result-links">
                    {result.log_path && (
                      <a href={result.log_path} target="_blank" rel="noopener noreferrer">
                        View Log
                      </a>
                    )}
                    {result.report_path && (
                      <a href={result.report_path} target="_blank" rel="noopener noreferrer">
                        View Report
                      </a>
                    )}
                  </div>
                )}
              </motion.div>
            ))
          ) : (
            <p className="no-results">No detailed results available</p>
          )}
        </div>
      </div>
    </div>
  )
}

export default ExecutionResultsTab
