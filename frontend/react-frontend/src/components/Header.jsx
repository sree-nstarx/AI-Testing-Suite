import { motion } from 'framer-motion'
import { FaRobot } from 'react-icons/fa'
import '../styles/Header.css'

const Header = () => {
  return (
    <motion.header
      className="header"
      initial={{ y: -100, opacity: 0 }}
      animate={{ y: 0, opacity: 1 }}
      transition={{ duration: 0.5 }}
    >
      <div className="header-content">
        <div className="logo-section">
          <div className="logo-container">
            <img
              src="/Nstarx.png"
              alt="NStarX Logo"
              className="logo-img"
              onError={(e) => {
                e.target.style.display = 'none'
                e.target.nextSibling.style.display = 'flex'
              }}
            />
            <div className="logo-fallback" style={{display: 'none'}}>
              <FaRobot size={50} />
              <span>NStarX</span>
            </div>
          </div>
        </div>

        <div className="title-section">
          <h1 className="main-title">
            <span className="gradient-text">AI Testing Suite</span>
          </h1>
          <p className="subtitle">
            ✨ Generate → Execute → Report | Fully Automated Test Generation
          </p>
        </div>
      </div>
    </motion.header>
  )
}

export default Header
