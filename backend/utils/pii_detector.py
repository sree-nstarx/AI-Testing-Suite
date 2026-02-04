"""
PII Detector - Detects and redacts Personally Identifiable Information
Helps with GDPR/CCPA compliance and data privacy
"""

import re
from typing import Dict, List


class PIIDetector:
    """Detects and redacts PII from text"""

    # Regex patterns for common PII types
    PATTERNS = {
        'email': r'\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b',
        'ssn': r'\b\d{3}-\d{2}-\d{4}\b',
        'phone': r'\b\d{3}[-.]?\d{3}[-.]?\d{4}\b',
        'credit_card': r'\b\d{4}[- ]?\d{4}[- ]?\d{4}[- ]?\d{4}\b',
        'ip_address': r'\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b',
        'api_key': r'\b(sk-[A-Za-z0-9]{32,}|AIza[A-Za-z0-9_-]{35})\b',
        'url_with_credentials': r'https?://[^:]+:[^@]+@[^\s]+'
    }

    def detect_pii(self, text: str) -> Dict[str, List[str]]:
        """
        Detect PII in text

        Args:
            text: Text to scan for PII

        Returns:
            Dict mapping PII type to list of found instances
        """
        findings = {}
        for pii_type, pattern in self.PATTERNS.items():
            matches = re.findall(pattern, text)
            if matches:
                findings[pii_type] = matches
        return findings

    def redact_pii(self, text: str) -> str:
        """
        Redact PII from text

        Args:
            text: Text to redact

        Returns:
            Text with PII redacted
        """
        redacted = text

        # Redact emails
        redacted = re.sub(self.PATTERNS['email'], '***@***.***', redacted)

        # Redact SSN
        redacted = re.sub(self.PATTERNS['ssn'], '***-**-****', redacted)

        # Redact phone numbers
        redacted = re.sub(self.PATTERNS['phone'], '***-***-****', redacted)

        # Redact credit cards
        redacted = re.sub(self.PATTERNS['credit_card'], '**** **** **** ****', redacted)

        # Redact IP addresses
        redacted = re.sub(self.PATTERNS['ip_address'], '***.***.***.***', redacted)

        # Redact API keys
        redacted = re.sub(self.PATTERNS['api_key'], '***REDACTED_API_KEY***', redacted)

        # Redact URLs with credentials
        redacted = re.sub(self.PATTERNS['url_with_credentials'], 'https://***:***@***', redacted)

        return redacted

    def has_pii(self, text: str) -> bool:
        """
        Check if text contains any PII

        Args:
            text: Text to check

        Returns:
            True if PII found, False otherwise
        """
        return len(self.detect_pii(text)) > 0

    def mask_pii_in_text(self, text: str) -> tuple:
        """
        Mask PII in text with placeholders and return mapping for restoration

        Args:
            text: Text to mask

        Returns:
            Tuple of (masked_text, pii_mapping dict)
        """
        masked_text = text
        pii_mapping = {}
        counter = 0

        # Find and mask each type of PII
        for pii_type, pattern in self.PATTERNS.items():
            matches = re.findall(pattern, text)
            for match in matches:
                placeholder = f"[{pii_type.upper()}_{counter}]"
                pii_mapping[placeholder] = match
                masked_text = masked_text.replace(match, placeholder, 1)
                counter += 1

        return masked_text, pii_mapping

    def unmask_pii_in_text(self, text: str, pii_mapping: Dict[str, str]) -> str:
        """
        Restore PII in text using the mapping from mask_pii_in_text

        Args:
            text: Masked text
            pii_mapping: Mapping from mask_pii_in_text

        Returns:
            Text with PII restored
        """
        unmasked_text = text
        for placeholder, original in pii_mapping.items():
            unmasked_text = unmasked_text.replace(placeholder, original)
        return unmasked_text

    def unmask_pii_in_code(self, code: str, pii_mapping: Dict[str, str]) -> str:
        """
        Restore PII in generated code using the mapping from mask_pii_in_text
        Alias for unmask_pii_in_text for code-specific context

        Args:
            code: Generated code with masked PII
            pii_mapping: Mapping from mask_pii_in_text

        Returns:
            Code with PII restored
        """
        return self.unmask_pii_in_text(code, pii_mapping)

    def redact_file(self, file_path: str, output_path: str = None) -> bool:
        """
        Redact PII from a file

        Args:
            file_path: Input file path
            output_path: Output file path (if None, overwrites input)

        Returns:
            True if successful, False otherwise
        """
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                content = f.read()

            redacted_content = self.redact_pii(content)

            output = output_path if output_path else file_path
            with open(output, 'w', encoding='utf-8') as f:
                f.write(redacted_content)

            return True
        except Exception as e:
            print(f"Error redacting file: {e}")
            return False


# Create global instance
pii_detector = PIIDetector()
