import React, { useState, useEffect, useRef } from 'react';
import axios from 'axios';
import './ClaudeChat.css';
import MessageRenderer from './MessageRenderer';

const ClaudeChat = () => {
  const [messages, setMessages] = useState([]);
  const [inputMessage, setInputMessage] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [isMinimized, setIsMinimized] = useState(true);
  const [testCases, setTestCases] = useState({ smoke_tests: [], regression_tests: [] });
  const [selectedTest, setSelectedTest] = useState(null);
  const [apiKey, setApiKey] = useState(localStorage.getItem('anthropic_api_key') || '');
  const [showApiKeyInput, setShowApiKeyInput] = useState(!localStorage.getItem('anthropic_api_key'));
  const messagesEndRef = useRef(null);

  // Auto-scroll to bottom
  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  // Load test cases
  useEffect(() => {
    loadTestCases();
  }, []);

  const loadTestCases = async () => {
    try {
      const response = await axios.get('/api/test-cases/organized');
      setTestCases(response.data);
    } catch (error) {
      console.error('Error loading test cases:', error);
    }
  };

  const saveApiKey = () => {
    if (apiKey.trim()) {
      localStorage.setItem('anthropic_api_key', apiKey);
      setShowApiKeyInput(false);
      addSystemMessage('✅ API Key saved! You can now use AI Assistant chat.');
    }
  };

  const sendMessage = async () => {
    if (!inputMessage.trim()) return;

    if (!apiKey) {
      addSystemMessage('⚠️ Please enter your Anthropic API key first.');
      setShowApiKeyInput(true);
      return;
    }

    const userMessage = {
      role: 'user',
      content: inputMessage,
      timestamp: new Date().toISOString()
    };

    setMessages(prev => [...prev, userMessage]);
    setInputMessage('');
    setIsLoading(true);

    try {
      const response = await axios.post('/api/chat/send', {
        message: inputMessage,
        api_key: apiKey,
        context: selectedTest ? {
          test_name: selectedTest.name,
          test_type: selectedTest.type
        } : null
      });

      const assistantMessage = {
        role: 'assistant',
        content: response.data.message || response.data.error || 'No response from AI Assistant',
        actions: response.data.actions || [],
        tool_results: response.data.tool_results || [],
        timestamp: response.data.timestamp || new Date().toISOString()
      };

      setMessages(prev => [...prev, assistantMessage]);

      // Show tool execution summary if tools were used
      if (response.data.tool_results && response.data.tool_results.length > 0) {
        const toolSummary = response.data.tool_results.map(tr => {
          const inputStr = JSON.stringify(tr.input);
          const shortInput = inputStr.length > 60 ? inputStr.substring(0, 60) + '...' : inputStr;
          return `🔧 ${tr.tool}: ${shortInput}`;
        }).join('\n');
        addSystemMessage(`✅ Actions taken:\n${toolSummary}`);
      }

      // Handle automatic actions if needed
      if (response.data.actions && response.data.actions.length > 0) {
        handleActions(response.data.actions);
      }
    } catch (error) {
      const errorMessage = {
        role: 'error',
        content: `Error: ${error.response?.data?.detail || error.message}`,
        timestamp: new Date().toISOString()
      };
      setMessages(prev => [...prev, errorMessage]);
    } finally {
      setIsLoading(false);
    }
  };

  const handleActions = async (actions) => {
    for (const action of actions) {
      if (action.type === 'code_fix') {
        // Show notification that code fix is available
        addSystemMessage('💡 Code fix suggestion available in the message above');
      } else if (action.type === 'test_execution') {
        addSystemMessage('⏳ Test execution can be triggered from the test list');
      } else if (action.type === 'build') {
        addSystemMessage('🔨 Build command suggested - ready to execute');
      }
    }
  };

  const addSystemMessage = (content) => {
    const systemMessage = {
      role: 'system',
      content,
      timestamp: new Date().toISOString()
    };
    setMessages(prev => [...prev, systemMessage]);
  };

  const analyzeFailure = async (testName, testType) => {
    setIsLoading(true);

    try {
      const response = await axios.post('/api/chat/analyze-failure', {
        test_name: testName,
        test_type: testType
      });

      const assistantMessage = {
        role: 'assistant',
        content: response.data.message,
        timestamp: response.data.timestamp
      };

      setMessages(prev => [...prev, assistantMessage]);
    } catch (error) {
      addSystemMessage(`❌ Error analyzing failure: ${error.response?.data?.detail || error.message}`);
    } finally {
      setIsLoading(false);
    }
  };

  const fixCode = async (testName, testType, errorMessage = null) => {
    setIsLoading(true);

    try {
      const response = await axios.post('/api/chat/fix-code', {
        test_name: testName,
        test_type: testType,
        error_message: errorMessage
      });

      const assistantMessage = {
        role: 'assistant',
        content: response.data.message,
        file_path: response.data.file_path,
        timestamp: response.data.timestamp
      };

      setMessages(prev => [...prev, assistantMessage]);
    } catch (error) {
      addSystemMessage(`❌ Error fixing code: ${error.response?.data?.detail || error.message}`);
    } finally {
      setIsLoading(false);
    }
  };

  const executeTest = async (testName, testType) => {
    setIsLoading(true);

    const executionMessage = {
      role: 'system',
      content: `🚀 Executing test: ${testName} (${testType})...`,
      timestamp: new Date().toISOString()
    };
    setMessages(prev => [...prev, executionMessage]);

    try {
      const response = await axios.post('/api/chat/execute-test', {
        test_name: testName,
        test_type: testType
      });

      const resultMessage = {
        role: 'system',
        content: response.data.success
          ? `✅ Test passed: ${testName}`
          : `❌ Test failed: ${testName}\n\nWould you like me to analyze the failure?`,
        testResult: response.data,
        timestamp: new Date().toISOString()
      };

      setMessages(prev => [...prev, resultMessage]);

      // If test failed, offer to analyze
      if (!response.data.success) {
        setSelectedTest({ name: testName, type: testType });
      }
    } catch (error) {
      addSystemMessage(`❌ Error executing test: ${error.response?.data?.detail || error.message}`);
    } finally {
      setIsLoading(false);
    }
  };

  const handleKeyPress = (e) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      sendMessage();
    }
  };

  const clearChat = () => {
    setMessages([]);
    setSelectedTest(null);
    axios.post('/api/chat/clear').catch(console.error);
  };

  const suggestedPrompts = [
    "Analyze the latest test failure",
    "Fix the build errors",
    "Show me all failed tests",
    "Run smoke tests",
    "Help me debug this test"
  ];

  return (
    <div className={`claude-chat-container ${isMinimized ? 'minimized' : ''}`}>
      <div className="chat-header">
        <div className="header-left">
          <div className="claude-icon">🤖</div>
          <div className="header-title">
            <h3>AI Assistant</h3>
            <span className="status-badge">
              {isLoading ? '⏳ Thinking...' : ''}
            </span>
          </div>
        </div>
        <div className="header-actions">
          <button className="icon-button" onClick={clearChat} title="Clear chat">
            🗑️
          </button>
          <button className="icon-button" onClick={() => setIsMinimized(!isMinimized)} title={isMinimized ? "Expand" : "Minimize"}>
            {isMinimized ? '⬆️' : '⬇️'}
          </button>
        </div>
      </div>

      {!isMinimized && (
        <>
          <div className="chat-body">
            {showApiKeyInput && (
              <div className="api-key-banner">
                <h3>🔑 Enter Your Anthropic API Key</h3>
                <p>Get your API key from: <a href="https://console.anthropic.com/" target="_blank" rel="noopener noreferrer">console.anthropic.com</a></p>
                <div className="api-key-input-container">
                  <input
                    type="password"
                    placeholder="sk-ant-api03-..."
                    value={apiKey}
                    onChange={(e) => setApiKey(e.target.value)}
                    className="api-key-input"
                  />
                  <button onClick={saveApiKey} className="save-key-button">
                    Save Key
                  </button>
                </div>
              </div>
            )}

            {messages.length === 0 && !showApiKeyInput && (
              <div className="welcome-message">
                <h2>👋 Hello! I'm your AI Assistant</h2>
                <p>I can help you with:</p>
                <ul>
                  <li>🔍 Analyzing test failures</li>
                  <li>🛠️ Fixing code errors</li>
                  <li>🚀 Running and debugging tests</li>
                  <li>📊 Organizing test results</li>
                  <li>💡 Best practices and suggestions</li>
                </ul>
                <div className="suggested-prompts">
                  <p><strong>Try asking:</strong></p>
                  {suggestedPrompts.map((prompt, index) => (
                    <button
                      key={index}
                      className="suggested-prompt"
                      onClick={() => setInputMessage(prompt)}
                    >
                      {prompt}
                    </button>
                  ))}
                </div>
              </div>
            )}

            {messages.map((message, index) => (
              <div key={index} className={`message message-${message.role}`}>
                <div className="message-avatar">
                  {message.role === 'user' ? '👤' : message.role === 'assistant' ? '🤖' : '⚙️'}
                </div>
                <div className="message-content">
                  <MessageRenderer
                    content={message.content}
                    toolResults={message.tool_results}
                  />
                  {message.file_path && (
                    <div className="message-metadata">
                      📄 File: <code>{message.file_path}</code>
                    </div>
                  )}
                  {message.actions && message.actions.length > 0 && (
                    <div className="message-actions">
                      {message.actions.map((action, i) => (
                        <button key={i} className="action-button">
                          {action.description}
                        </button>
                      ))}
                    </div>
                  )}
                  <div className="message-timestamp">
                    {new Date(message.timestamp).toLocaleTimeString()}
                  </div>
                </div>
              </div>
            ))}

            {isLoading && (
              <div className="message message-assistant">
                <div className="message-avatar">🤖</div>
                <div className="message-content">
                  <div className="typing-indicator">
                    <span></span>
                    <span></span>
                    <span></span>
                  </div>
                </div>
              </div>
            )}

            <div ref={messagesEndRef} />
          </div>

          <div className="chat-footer">
            {selectedTest && (
              <div className="selected-test-banner">
                <span>📋 Context: {selectedTest.name} ({selectedTest.type})</span>
                <button onClick={() => setSelectedTest(null)}>✕</button>
              </div>
            )}

            <div className="quick-actions">
              <button
                className="quick-action-btn"
                onClick={() => setInputMessage("Analyze the latest test failure")}
                disabled={isLoading}
              >
                🔍 Analyze Failure
              </button>
              <button
                className="quick-action-btn"
                onClick={() => setInputMessage("Fix the build errors")}
                disabled={isLoading}
              >
                🛠️ Fix Build
              </button>
              <button
                className="quick-action-btn"
                onClick={() => setInputMessage("Show me all test results")}
                disabled={isLoading}
              >
                📊 View Results
              </button>
            </div>

            <div className="input-container">
              <textarea
                className="chat-input"
                placeholder="Ask AI Assistant to fix code, run tests, or analyze failures..."
                value={inputMessage}
                onChange={(e) => setInputMessage(e.target.value)}
                onKeyPress={handleKeyPress}
                disabled={isLoading}
                rows="3"
              />
              <button
                className="send-button"
                onClick={sendMessage}
                disabled={isLoading || !inputMessage.trim()}
              >
                {isLoading ? '⏳' : '📤'} Send
              </button>
            </div>
          </div>
        </>
      )}
    </div>
  );
};

export default ClaudeChat;
