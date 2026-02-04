"""
AI Providers Module
Supports multiple AI providers for element detection, test generation, and more

Available Providers:
- Ollama (Local): Free, local LLM for test generation
- Gemini (Google): Google's Generative AI with vision capabilities
- Claude (Anthropic): Anthropic's Claude with vision (used in main ai_element_detector.py)
- MultiProvider: Unified interface for all providers

Features:
- Element detection from screenshots
- Self-healing locator generation
- iFrame detection
- XPath/CSS generation
- Test code generation
"""

from .ollama_provider import ollama_provider, OllamaProvider
from .gemini_provider import gemini_provider, GeminiProvider
from .multi_provider_detector import multi_provider_detector, MultiProviderDetector, AIProvider

__all__ = [
    # Ollama (Local LLM)
    'ollama_provider',
    'OllamaProvider',

    # Gemini (Google AI)
    'gemini_provider',
    'GeminiProvider',

    # Multi-provider unified interface
    'multi_provider_detector',
    'MultiProviderDetector',
    'AIProvider',
]
