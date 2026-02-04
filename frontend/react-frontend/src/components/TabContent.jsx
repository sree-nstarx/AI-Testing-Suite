import React from 'react'
import { motion } from 'framer-motion'
import {
  FaEdit,
  FaCode,
  FaRocket,
  FaChartBar,
  FaBook
} from 'react-icons/fa'
import InputTab from './tabs/InputTab'
import GeneratedTestsTab from './tabs/GeneratedTestsTab'
import ExecutionResultsTab from './tabs/ExecutionResultsTab'
import ReportsTab from './tabs/ReportsTab'
import DocumentationTab from './tabs/DocumentationTab'
import '../styles/TabContent.css'

const tabs = [
  { id: 'input', label: 'Input', icon: FaEdit },
  { id: 'generated', label: 'Generated Tests', icon: FaCode },
  { id: 'execution', label: 'Execution Results', icon: FaRocket },
  { id: 'reports', label: 'Reports', icon: FaChartBar },
  { id: 'docs', label: 'Documentation', icon: FaBook }
]

const TabContent = ({
  activeTab,
  setActiveTab,
  config,
  testCases,
  setTestCases,
  generatedFiles,
  setGeneratedFiles,
  executionResults,
  setExecutionResults
}) => {
  const [reportFilter, setReportFilter] = React.useState(null)

  const handleViewReports = (testName) => {
    setReportFilter(testName)
    setActiveTab('reports')
  }

  return (
    <div className="tab-content-container">
      {/* Tab Navigation */}
      <div className="tabs-nav">
        {tabs.map((tab) => {
          const Icon = tab.icon
          return (
            <motion.button
              key={tab.id}
              className={`tab-button ${activeTab === tab.id ? 'active' : ''}`}
              onClick={() => {
                setActiveTab(tab.id)
                // Clear filter when switching to reports manually
                if (tab.id === 'reports' && activeTab !== 'reports') {
                  setReportFilter(null)
                }
              }}
              whileHover={{ scale: 1.05 }}
              whileTap={{ scale: 0.95 }}
            >
              <Icon />
              <span>{tab.label}</span>
            </motion.button>
          )
        })}
      </div>

      {/* Tab Content */}
      <motion.div
        className="tab-panel"
        key={activeTab}
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        exit={{ opacity: 0, y: -20 }}
        transition={{ duration: 0.3 }}
      >
        {activeTab === 'input' && (
          <InputTab
            config={config}
            setGeneratedFiles={setGeneratedFiles}
            setExecutionResults={setExecutionResults}
          />
        )}

        {activeTab === 'generated' && (
          <GeneratedTestsTab
            generatedFiles={generatedFiles}
            setExecutionResults={setExecutionResults}
            autoExecute={config.autoExecute}
            onViewReports={handleViewReports}
          />
        )}

        {activeTab === 'execution' && (
          <ExecutionResultsTab
            executionResults={executionResults}
          />
        )}

        {activeTab === 'reports' && (
          <ReportsTab filterTestName={reportFilter} />
        )}

        {activeTab === 'docs' && (
          <DocumentationTab />
        )}
      </motion.div>
    </div>
  )
}

export default TabContent
