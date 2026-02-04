# PII Security & Data Protection

## Overview
This document outlines PII (Personally Identifiable Information) security measures implemented to protect sensitive data when using AI providers.

## Implemented Security Features

### 1. Automatic PII Masking (NEW)
**Location**: `src/utils/pii_detector.py`

Before sending to AI APIs, the system automatically detects and masks:
- **SSN**: `123-45-6789` → `[SSN_1]`
- **Phone**: `555-123-4567` → `[PHONE_1]`
- **Email**: `user@example.com` → `[EMAIL_1]`
- **Credit Card**: `1234-5678-9012-3456` → `[CREDIT_CARD_1]`
- **DOB**: `01/15/1990` → `[DATE_OF_BIRTH_1]`

### 2. Screenshot Blurring
- Automatically blurs form input fields
- Uses OpenCV edge detection
- No PII visible in UI

## Claude API Security Assessment

### Anthropic's Security:
✅ **No Training on Customer Data** (per terms of service)
✅ **SOC 2 Type II Certified**
✅ **Encrypted in Transit** (HTTPS/TLS)
⚠️ **Data Retention**: Prompts may be temporarily stored
❌ **HIPAA BAA**: Not available

### Risk Levels:
🔴 **HIGH RISK**: Real PHI, SSN, Medical Records → **Use Ollama only**
🟠 **MEDIUM RISK**: PII with masking → **Acceptable with precautions**
🟢 **LOW RISK**: Test data, public info → **Safe**

## Best Practices

### Maximum Security: Use Ollama
```bash
ollama pull qwen2.5-coder:7b
ollama serve
```
Benefits:
- All processing happens locally
- No external API calls
- Full HIPAA/GDPR compliance

### When Using Claude/OpenAI:
1. **Always use test data only**
2. **Check masking logs**: Look for `🔒 PII Security: Masked X values`
3. **Review generated code** before use
4. **Use dedicated test environment**

## Monitoring

Check backend logs for PII masking:
```bash
tail -f /tmp/regression_backend.log | grep "PII Security"
```

Example output:
```
🔒 PII Security: Masked 2 sensitive values before sending to AI
   [SSN_1] -> 12***-**-**89
   [EMAIL_1] -> te**@ex******.com
🔓 PII Security: Restored 2 sensitive values in generated code
```

## Compliance Checklist
- [ ] Using Ollama for sensitive data
- [ ] PII masking enabled and working
- [ ] Only test data in prompts
- [ ] Screenshots blurred
- [ ] Security logs monitored

---
**Version**: 1.0 | **Last Updated**: 2025-12-17
