import { useState } from 'react'
import { motion } from 'framer-motion'
import { FaFileAlt, FaFileCsv, FaFileCode, FaRocket, FaSpinner, FaImage } from 'react-icons/fa'
import { toast } from 'react-toastify'
import { useDropzone } from 'react-dropzone'
import Papa from 'papaparse'
import axios from 'axios'
import '../../styles/InputTab.css'

const InputTab = ({ config, setGeneratedFiles, setExecutionResults }) => {
  const [inputMethod, setInputMethod] = useState('text')
  const [loading, setLoading] = useState(false)
  const [progress, setProgress] = useState(0)

  // Plain Text State
  const [textForm, setTextForm] = useState({
    url: '',
    username: '',
    password: '',
    testName: '',
    description: '',
    instructions: '',
    expectedResult: ''
  })

  // CSV State
  const [csvFile, setCsvFile] = useState(null)
  const [csvData, setCsvData] = useState(null)
  const [baseUrl, setBaseUrl] = useState('')
  const [namespace, setNamespace] = useState('AutomatedTests')

  // JSON State
  const [jsonFile, setJsonFile] = useState(null)
  const [jsonData, setJsonData] = useState(null)

  // Screenshot State
  const [screenshotFiles, setScreenshotFiles] = useState([])
  const [screenshotPreviews, setScreenshotPreviews] = useState([])
  const [generationMode, setGenerationMode] = useState('test_case') // 'test_case' or 'input_steps'
  const [screenshotForm, setScreenshotForm] = useState({
    testName: '',
    url: '',
    description: ''
  })

  const handleTextSubmit = async (e) => {
    e.preventDefault()

    // Only check API key for non-Ollama providers
    if (config.aiProvider !== 'ollama' && !config.apiKey) {
      toast.error('Please configure your API key in the sidebar!')
      return
    }

    if (!textForm.url || !textForm.instructions) {
      toast.warning('Please fill in URL and test instructions!')
      return
    }

    setLoading(true)
    setProgress(0)

    try {
      const progressInterval = setInterval(() => {
        setProgress(prev => Math.min(prev + 10, 90))
      }, 500)

      const response = await axios.post('/api/generate/text', {
        ...textForm,
        config
      })

      clearInterval(progressInterval)
      setProgress(100)

      if (response.data.success) {
        setGeneratedFiles(prev => [...prev, response.data.file])
        toast.success('Test case generated successfully!', { icon: '🎉' })

        // Auto-execute if enabled
        if (config.autoExecute) {
          setTimeout(() => handleExecuteTests([response.data.file.testName]), 1000)
        }
      }
    } catch (error) {
      toast.error(`Error: ${error.response?.data?.message || error.message}`)
    } finally {
      setLoading(false)
      setProgress(0)
    }
  }

  const handleCsvUpload = async () => {
    // Only check API key for non-Ollama providers
    if (config.aiProvider !== 'ollama' && !config.apiKey) {
      toast.error('Please configure your API key in the sidebar!')
      return
    }

    if (!csvData || !baseUrl) {
      toast.warning('Please upload CSV file and provide base URL!')
      return
    }

    setLoading(true)
    setProgress(0)

    try {
      const progressInterval = setInterval(() => {
        setProgress(prev => Math.min(prev + 5, 85))
      }, 800)

      const response = await axios.post('/api/generate/csv', {
        csvData: csvData.data,
        baseUrl,
        namespace,
        config
      })

      clearInterval(progressInterval)
      setProgress(100)

      if (response.data.success) {
        setGeneratedFiles(prev => [...prev, ...response.data.files])
        toast.success(`Generated ${response.data.files.length} test case(s)!`, { icon: '🎉' })

        // Auto-execute if enabled
        if (config.autoExecute) {
          const testNames = response.data.files.map(f => f.testName)
          setTimeout(() => handleExecuteTests(testNames), 1500)
        }
      }
    } catch (error) {
      toast.error(`Error: ${error.response?.data?.message || error.message}`)
    } finally {
      setLoading(false)
      setProgress(0)
    }
  }

  const handleJsonUpload = async () => {
    // Only check API key for non-Ollama providers
    if (config.aiProvider !== 'ollama' && !config.apiKey) {
      toast.error('Please configure your API key in the sidebar!')
      return
    }

    if (!jsonData) {
      toast.warning('Please upload a JSON file!')
      return
    }

    setLoading(true)
    setProgress(0)

    try {
      const progressInterval = setInterval(() => {
        setProgress(prev => Math.min(prev + 5, 85))
      }, 800)

      const response = await axios.post('/api/generate/json', {
        jsonData,
        config
      })

      clearInterval(progressInterval)
      setProgress(100)

      if (response.data.success) {
        setGeneratedFiles(prev => [...prev, ...response.data.files])
        toast.success(`Generated ${response.data.files.length} test case(s)!`, { icon: '🎉' })
      }
    } catch (error) {
      toast.error(`Error: ${error.response?.data?.message || error.message}`)
    } finally {
      setLoading(false)
      setProgress(0)
    }
  }

  const handleExecuteTests = async (testNames) => {
    try {
      toast.info('Building and executing tests...', { autoClose: 2000 })

      const response = await axios.post('/api/execute', {
        testNames
      })

      if (response.data.success) {
        setExecutionResults(prev => [...prev, response.data.results])
        toast.success('Tests executed successfully!', { icon: '✅' })
      }
    } catch (error) {
      toast.error(`Execution error: ${error.response?.data?.message || error.message}`)
    }
  }

  // CSV Dropzone
  const {getRootProps: getCsvRootProps, getInputProps: getCsvInputProps} = useDropzone({
    accept: { 'text/csv': ['.csv'] },
    maxFiles: 1,
    onDrop: (acceptedFiles) => {
      const file = acceptedFiles[0]
      setCsvFile(file)

      Papa.parse(file, {
        header: true,
        complete: (results) => {
          setCsvData(results)
          toast.success(`Loaded ${results.data.length} test case(s)`)
        },
        error: (error) => {
          toast.error(`Error parsing CSV: ${error.message}`)
        }
      })
    }
  })

  // JSON Dropzone
  const {getRootProps: getJsonRootProps, getInputProps: getJsonInputProps} = useDropzone({
    accept: { 'application/json': ['.json'] },
    maxFiles: 1,
    onDrop: (acceptedFiles) => {
      const file = acceptedFiles[0]
      setJsonFile(file)

      const reader = new FileReader()
      reader.onload = (e) => {
        try {
          const data = JSON.parse(e.target.result)
          setJsonData(data)
          toast.success(`Loaded ${data.test_cases?.length || 0} test case(s)`)
        } catch (error) {
          toast.error(`Error parsing JSON: ${error.message}`)
        }
      }
      reader.readAsText(file)
    }
  })

  // Screenshot Dropzone - Multiple files support
  const {getRootProps: getScreenshotRootProps, getInputProps: getScreenshotInputProps} = useDropzone({
    accept: { 'image/*': ['.png', '.jpg', '.jpeg', '.gif', '.webp'] },
    maxFiles: 10,
    onDrop: (acceptedFiles) => {
      setScreenshotFiles(acceptedFiles)

      // Create preview URLs for all screenshots
      const previews = acceptedFiles.map(file => ({
        file,
        preview: URL.createObjectURL(file)
      }))
      setScreenshotPreviews(previews)

      toast.success(`Loaded ${acceptedFiles.length} screenshot(s)`, { icon: '📸' })
    }
  })

  const handleScreenshotUpload = async () => {
    if (!screenshotFiles.length) {
      toast.warning('Please upload at least one screenshot!')
      return
    }

    if (!screenshotForm.testName || !screenshotForm.url) {
      toast.warning('Please provide test name and URL!')
      return
    }

    setLoading(true)
    setProgress(0)

    try {
      const progressInterval = setInterval(() => {
        setProgress(prev => Math.min(prev + 8, 85))
      }, 1000)

      // Convert all screenshots to base64
      const screenshotBase64Array = await Promise.all(
        screenshotFiles.map(file => {
          return new Promise((resolve, reject) => {
            const reader = new FileReader()
            reader.onload = (e) => resolve(e.target.result)
            reader.onerror = reject
            reader.readAsDataURL(file)
          })
        })
      )

      const response = await axios.post('/api/generate/screenshot', {
        screenshots: screenshotBase64Array,
        testName: screenshotForm.testName,
        url: screenshotForm.url,
        description: screenshotForm.description,
        testType: config.testType,
        generationMode: generationMode // 'test_case' or 'input_steps'
      })

      clearInterval(progressInterval)
      setProgress(100)

      if (response.data.success) {
        if (response.data.mode === 'test_case') {
          setGeneratedFiles(prev => [...prev, response.data.file_info])
          toast.success(`Test case generated from ${screenshotFiles.length} screenshot(s)!`, { icon: '🎉' })

          // Auto-execute if enabled
          if (config.autoExecute) {
            setTimeout(() => handleExecuteTests([response.data.file_info.testName]), 1000)
          }
        } else {
          // Input steps mode - show the generated steps
          toast.success(`Input steps generated from ${screenshotFiles.length} screenshot(s)!`, { icon: '📝' })

          // Create a downloadable text file with the steps
          const blob = new Blob([response.data.input_steps], { type: 'text/plain' })
          const url = window.URL.createObjectURL(blob)
          const a = document.createElement('a')
          a.href = url
          a.download = `${screenshotForm.testName}_InputSteps.txt`
          document.body.appendChild(a)
          a.click()
          document.body.removeChild(a)
          window.URL.revokeObjectURL(url)
        }

        // Show element detection info
        if (response.data.elements_detected?.length > 0) {
          toast.info(`Detected ${response.data.elements_detected.length} UI elements`, { autoClose: 3000 })
        }
      }
    } catch (error) {
      toast.error(`Error: ${error.response?.data?.detail || error.message}`)
    } finally {
      setLoading(false)
      setProgress(0)
    }
  }

  const removeScreenshot = (index) => {
    setScreenshotFiles(prev => prev.filter((_, i) => i !== index))
    setScreenshotPreviews(prev => {
      // Revoke object URL to free memory
      URL.revokeObjectURL(prev[index].preview)
      return prev.filter((_, i) => i !== index)
    })
  }

  return (
    <div className="input-tab">
      <h2 className="tab-title">Input Test Cases</h2>

      {/* Input Method Selector */}
      <div className="input-method-selector">
        <button
          className={`method-btn ${inputMethod === 'text' ? 'active' : ''}`}
          onClick={() => setInputMethod('text')}
        >
          <FaFileAlt />
          <span>Plain Text</span>
        </button>
        <button
          className={`method-btn ${inputMethod === 'csv' ? 'active' : ''}`}
          onClick={() => setInputMethod('csv')}
        >
          <FaFileCsv />
          <span>CSV File</span>
        </button>
        <button
          className={`method-btn ${inputMethod === 'json' ? 'active' : ''}`}
          onClick={() => setInputMethod('json')}
        >
          <FaFileCode />
          <span>JSON File</span>
        </button>
        <button
          className={`method-btn ${inputMethod === 'screenshot' ? 'active' : ''}`}
          onClick={() => setInputMethod('screenshot')}
        >
          <FaImage />
          <span>Screenshot Upload</span>
        </button>
      </div>

      {/* Progress Bar */}
      {loading && (
        <div className="progress-container">
          <div className="progress-bar">
            <motion.div
              className="progress-fill"
              initial={{ width: 0 }}
              animate={{ width: `${progress}%` }}
              transition={{ duration: 0.3 }}
            />
          </div>
          <p className="progress-text">
            <FaSpinner className="spinner-icon" />
            {progress < 30 ? 'Analyzing application...' :
             progress < 60 ? 'Detecting elements...' :
             progress < 90 ? 'Generating test cases...' :
             'Finalizing...'}
          </p>
        </div>
      )}

      {/* Plain Text Input */}
      {inputMethod === 'text' && (
        <motion.form
          className="text-form"
          onSubmit={handleTextSubmit}
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
        >
          <div className="form-row">
            <div className="form-group">
              <label>Application URL *</label>
              <input
                type="url"
                value={textForm.url}
                onChange={(e) => setTextForm({...textForm, url: e.target.value})}
                placeholder="https://example.com"
                required
              />
            </div>
            <div className="form-group">
              <label>Test Case Name</label>
              <input
                type="text"
                value={textForm.testName}
                onChange={(e) => setTextForm({...textForm, testName: e.target.value})}
                placeholder="Login Test"
              />
            </div>
          </div>

          <div className="form-row">
            <div className="form-group">
              <label>Username</label>
              <input
                type="text"
                value={textForm.username}
                onChange={(e) => setTextForm({...textForm, username: e.target.value})}
                placeholder="testuser"
              />
            </div>
            <div className="form-group">
              <label>Password</label>
              <input
                type="password"
                value={textForm.password}
                onChange={(e) => setTextForm({...textForm, password: e.target.value})}
                placeholder="password123"
              />
            </div>
          </div>

          <div className="form-group">
            <label>Test Description</label>
            <textarea
              value={textForm.description}
              onChange={(e) => setTextForm({...textForm, description: e.target.value})}
              placeholder="Verify login functionality"
              rows={2}
            />
          </div>

          <div className="form-group">
            <label>Test Instructions * (one per line)</label>
            <textarea
              value={textForm.instructions}
              onChange={(e) => setTextForm({...textForm, instructions: e.target.value})}
              placeholder="Example:&#10;1. Navigate to login page&#10;2. Enter username&#10;3. Enter password&#10;4. Click login button&#10;5. Verify dashboard is displayed"
              rows={8}
              required
            />
          </div>

          <div className="form-group">
            <label>Expected Result</label>
            <textarea
              value={textForm.expectedResult}
              onChange={(e) => setTextForm({...textForm, expectedResult: e.target.value})}
              placeholder="User should be logged in and redirected to dashboard"
              rows={3}
            />
          </div>

          <button
            type="submit"
            className="btn btn-primary submit-btn"
            disabled={loading}
          >
            {loading ? <FaSpinner className="spinner-icon" /> : <FaRocket />}
            Generate Test Case
          </button>
        </motion.form>
      )}

      {/* CSV Input */}
      {inputMethod === 'csv' && (
        <motion.div
          className="csv-form"
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
        >
          <div className="info-box">
            <h4>📋 CSV Format</h4>
            <p>S.No | Test Case Description | Pre conditions | Test case Steps | Expected Results</p>
          </div>

          <div {...getCsvRootProps()} className="dropzone">
            <input {...getCsvInputProps()} />
            <FaFileCsv size={48} />
            <p>Drag & drop CSV file here, or click to select</p>
            {csvFile && <span className="file-name">✓ {csvFile.name}</span>}
          </div>

          {csvData && (
            <>
              <div className="csv-preview card">
                <h4>Preview ({csvData.data.length} rows)</h4>
                <div className="table-container">
                  <table>
                    <thead>
                      <tr>
                        {csvData.meta.fields.map((field, idx) => (
                          <th key={idx}>{field}</th>
                        ))}
                      </tr>
                    </thead>
                    <tbody>
                      {csvData.data.slice(0, 5).map((row, idx) => (
                        <tr key={idx}>
                          {csvData.meta.fields.map((field, fidx) => (
                            <td key={fidx}>{row[field]}</td>
                          ))}
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>

              <div className="form-row">
                <div className="form-group">
                  <label>Base URL *</label>
                  <input
                    type="url"
                    value={baseUrl}
                    onChange={(e) => setBaseUrl(e.target.value)}
                    placeholder="https://example.com"
                    required
                  />
                </div>
                <div className="form-group">
                  <label>.NET Namespace</label>
                  <input
                    type="text"
                    value={namespace}
                    onChange={(e) => setNamespace(e.target.value)}
                    placeholder="AutomatedTests"
                  />
                </div>
              </div>

              <button
                onClick={handleCsvUpload}
                className="btn btn-primary submit-btn"
                disabled={loading}
              >
                {loading ? <FaSpinner className="spinner-icon" /> : <FaRocket />}
                Generate All Test Cases
              </button>
            </>
          )}
        </motion.div>
      )}

      {/* JSON Input */}
      {inputMethod === 'json' && (
        <motion.div
          className="json-form"
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
        >
          <div className="info-box">
            <h4>Sample JSON Format</h4>
            <pre>{JSON.stringify({
              "test_cases": [{
                "id": 1,
                "name": "Login Test",
                "description": "Verify login functionality",
                "preconditions": "Navigate to https://example.com",
                "steps": ["Enter username", "Enter password", "Click login"],
                "expected_result": "User logged in successfully"
              }]
            }, null, 2)}</pre>
          </div>

          <div {...getJsonRootProps()} className="dropzone">
            <input {...getJsonInputProps()} />
            <FaFileCode size={48} />
            <p>Drag & drop JSON file here, or click to select</p>
            {jsonFile && <span className="file-name">✓ {jsonFile.name}</span>}
          </div>

          {jsonData && (
            <>
              <div className="json-preview card">
                <h4>Loaded: {jsonData.test_cases?.length || 0} test case(s)</h4>
                <pre>{JSON.stringify(jsonData, null, 2)}</pre>
              </div>

              <button
                onClick={handleJsonUpload}
                className="btn btn-primary submit-btn"
                disabled={loading}
              >
                {loading ? <FaSpinner className="spinner-icon" /> : <FaRocket />}
                Generate All Test Cases
              </button>
            </>
          )}
        </motion.div>
      )}

      {/* Screenshot Upload Input */}
      {inputMethod === 'screenshot' && (
        <motion.div
          className="screenshot-form"
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
        >
          <div className="info-box">
            <h4>📸 AI-Powered Screenshot Analysis</h4>
            <p>Upload screenshots of your application to automatically generate test cases or input steps using AI element detection.</p>
            <ul style={{ fontSize: '0.9em', marginTop: '10px', paddingLeft: '20px' }}>
              <li><strong>Test Case Mode:</strong> Generate executable C# test code with self-healing locators</li>
              <li><strong>Input Steps Mode:</strong> Generate human-readable test steps for manual testing</li>
              <li>Supports: Element detection, iframe detection, self-healing XPaths</li>
              <li>Upload up to 10 screenshots (sequential test steps)</li>
            </ul>
          </div>

          {/* Generation Mode Selector */}
          <div className="form-group">
            <label>Generation Mode *</label>
            <select
              value={generationMode}
              onChange={(e) => setGenerationMode(e.target.value)}
              className="form-control"
              style={{ padding: '10px', fontSize: '1em', borderRadius: '8px', border: '2px solid #ddd' }}
            >
              <option value="test_case">🧪 Generate Test Case (Executable C# Code)</option>
              <option value="input_steps">📝 Generate Input Steps (Human-Readable)</option>
            </select>
            <small style={{ color: '#666', marginTop: '5px', display: 'block' }}>
              {generationMode === 'test_case'
                ? 'Creates runnable C# test code with AI-detected elements and self-healing locators'
                : 'Creates formatted test steps document that can be used for manual testing or as input for test generation'}
            </small>
          </div>

          {/* Basic Info Form */}
          <div className="form-row">
            <div className="form-group">
              <label>Test Name *</label>
              <input
                type="text"
                value={screenshotForm.testName}
                onChange={(e) => setScreenshotForm({...screenshotForm, testName: e.target.value})}
                placeholder="Login Flow Test"
                required
              />
            </div>
            <div className="form-group">
              <label>Application URL *</label>
              <input
                type="url"
                value={screenshotForm.url}
                onChange={(e) => setScreenshotForm({...screenshotForm, url: e.target.value})}
                placeholder="https://example.com"
                required
              />
            </div>
          </div>

          <div className="form-group">
            <label>Test Description</label>
            <textarea
              value={screenshotForm.description}
              onChange={(e) => setScreenshotForm({...screenshotForm, description: e.target.value})}
              placeholder="Describe what this test verifies..."
              rows={3}
            />
          </div>

          {/* Screenshot Dropzone */}
          <div {...getScreenshotRootProps()} className="dropzone" style={{ borderColor: '#4CAF50' }}>
            <input {...getScreenshotInputProps()} />
            <FaImage size={48} style={{ color: '#4CAF50' }} />
            <p><strong>Drag & drop screenshots here, or click to select</strong></p>
            <p style={{ fontSize: '0.9em', color: '#666' }}>
              Supported formats: PNG, JPG, JPEG, GIF, WEBP (Max: 10 files)
            </p>
            {screenshotFiles.length > 0 && (
              <span className="file-name" style={{ color: '#4CAF50' }}>
                ✓ {screenshotFiles.length} screenshot(s) loaded
              </span>
            )}
          </div>

          {/* Screenshot Previews */}
          {screenshotPreviews.length > 0 && (
            <div className="screenshot-previews card">
              <h4>📷 Uploaded Screenshots ({screenshotPreviews.length})</h4>
              <div style={{
                display: 'grid',
                gridTemplateColumns: 'repeat(auto-fill, minmax(200px, 1fr))',
                gap: '15px',
                marginTop: '15px'
              }}>
                {screenshotPreviews.map((preview, index) => (
                  <div
                    key={index}
                    style={{
                      position: 'relative',
                      border: '2px solid #ddd',
                      borderRadius: '8px',
                      overflow: 'hidden',
                      backgroundColor: '#f9f9f9'
                    }}
                  >
                    <img
                      src={preview.preview}
                      alt={`Screenshot ${index + 1}`}
                      style={{
                        width: '100%',
                        height: '150px',
                        objectFit: 'cover',
                        display: 'block'
                      }}
                    />
                    <div style={{
                      padding: '8px',
                      fontSize: '0.85em',
                      backgroundColor: '#fff',
                      display: 'flex',
                      justifyContent: 'space-between',
                      alignItems: 'center'
                    }}>
                      <span>Step {index + 1}</span>
                      <button
                        onClick={() => removeScreenshot(index)}
                        style={{
                          background: '#ff4444',
                          color: 'white',
                          border: 'none',
                          borderRadius: '4px',
                          padding: '4px 8px',
                          cursor: 'pointer',
                          fontSize: '0.9em'
                        }}
                      >
                        Remove
                      </button>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

          {/* Generate Button */}
          <button
            onClick={handleScreenshotUpload}
            className="btn btn-primary submit-btn"
            disabled={loading || screenshotFiles.length === 0}
            style={{
              marginTop: '20px',
              background: screenshotFiles.length > 0 ? 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)' : '#ccc'
            }}
          >
            {loading ? <FaSpinner className="spinner-icon" /> : <FaRocket />}
            {generationMode === 'test_case'
              ? `Generate Test Case from ${screenshotFiles.length || 0} Screenshot(s)`
              : `Generate Input Steps from ${screenshotFiles.length || 0} Screenshot(s)`
            }
          </button>

          {generationMode === 'input_steps' && screenshotFiles.length > 0 && (
            <div className="info-box" style={{ marginTop: '15px', backgroundColor: '#e3f2fd' }}>
              <p style={{ margin: 0, fontSize: '0.9em' }}>
                💡 <strong>Tip:</strong> Generated input steps will be automatically downloaded as a text file.
                You can use these steps as input in the "Plain Text" tab to generate a complete test case.
              </p>
            </div>
          )}
        </motion.div>
      )}
    </div>
  )
}

export default InputTab
