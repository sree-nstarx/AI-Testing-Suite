"""
AI Testing Suite - Streamlit Application
Enterprise-level AI-powered test case generator for .NET
"""

import streamlit as st
import os
import sys
from pathlib import Path

# Add src to path
sys.path.insert(0, str(Path(__file__).parent / "src"))

from ui.main_ui import MainUI

def main():
    """Main application entry point"""
    st.set_page_config(
        page_title="AI Testing Suite",
        page_icon="🤖",
        layout="wide",
        initial_sidebar_state="expanded"
    )

    # Initialize and run main UI
    ui = MainUI()
    ui.render()

if __name__ == "__main__":
    main()
