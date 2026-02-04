import React from 'react';
import ReactMarkdown from 'react-markdown';
import { Prism as SyntaxHighlighter } from 'react-syntax-highlighter';
import { vscDarkPlus } from 'react-syntax-highlighter/dist/esm/styles/prism';

const MessageRenderer = ({ content, toolResults }) => {
  return (
    <div className="message-renderer">
      <ReactMarkdown
        components={{
          code({ node, inline, className, children, ...props }) {
            const match = /language-(\w+)/.exec(className || '');
            const language = match ? match[1] : '';

            return !inline ? (
              <div className="code-block-container">
                {language && (
                  <div className="code-block-header">
                    <span className="code-language">{language}</span>
                    <button
                      className="copy-button"
                      onClick={() => {
                        navigator.clipboard.writeText(String(children).replace(/\n$/, ''));
                      }}
                    >
                      📋 Copy
                    </button>
                  </div>
                )}
                <SyntaxHighlighter
                  style={vscDarkPlus}
                  language={language || 'text'}
                  PreTag="div"
                  customStyle={{
                    margin: 0,
                    borderRadius: language ? '0 0 6px 6px' : '6px',
                    fontSize: '0.9em'
                  }}
                  {...props}
                >
                  {String(children).replace(/\n$/, '')}
                </SyntaxHighlighter>
              </div>
            ) : (
              <code className="inline-code" {...props}>
                {children}
              </code>
            );
          },
          p({ children }) {
            return <p className="message-paragraph">{children}</p>;
          },
          ul({ children }) {
            return <ul className="message-list">{children}</ul>;
          },
          ol({ children }) {
            return <ol className="message-list-ordered">{children}</ol>;
          },
          li({ children }) {
            return <li className="message-list-item">{children}</li>;
          },
          h1({ children }) {
            return <h1 className="message-heading-1">{children}</h1>;
          },
          h2({ children }) {
            return <h2 className="message-heading-2">{children}</h2>;
          },
          h3({ children }) {
            return <h3 className="message-heading-3">{children}</h3>;
          },
          blockquote({ children }) {
            return <blockquote className="message-blockquote">{children}</blockquote>;
          },
          a({ href, children }) {
            return (
              <a href={href} target="_blank" rel="noopener noreferrer" className="message-link">
                {children}
              </a>
            );
          }
        }}
      >
        {content}
      </ReactMarkdown>

      {toolResults && toolResults.length > 0 && (
        <div className="tool-results-container">
          <div className="tool-results-header">
            🔧 Tools Used ({toolResults.length})
          </div>
          {toolResults.map((result, idx) => (
            <div key={idx} className="tool-result-item">
              <div className="tool-result-name">
                <span className="tool-icon">
                  {result.tool === 'read_file' ? '📖' :
                   result.tool === 'write_file' ? '✏️' :
                   result.tool === 'execute_command' ? '⚡' :
                   result.tool === 'list_files' ? '📁' : '🔧'}
                </span>
                <span className="tool-name-text">{result.tool}</span>
              </div>
              <div className="tool-result-input">
                <code>{JSON.stringify(result.input, null, 2)}</code>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default MessageRenderer;
