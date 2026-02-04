# Smoke Testing vs Regression Testing - Complete Guide

## Date: 2025-12-16

---

## 📋 Table of Contents
1. [Overview](#overview)
2. [Smoke Testing](#smoke-testing)
3. [Regression Testing](#regression-testing)
4. [Key Differences](#key-differences)
5. [Real-World Examples](#real-world-examples)
6. [Implementation in AI Testing Suite](#implementation)

---

## Overview

### What is Smoke Testing? 🔥
**Smoke Testing** (also called "Build Verification Testing") is a **preliminary** test to check if the **critical functionalities** of an application work correctly after a new build/deployment.

**Goal**: Verify that the application is **stable enough** for further testing.

**Analogy**: Like checking if a car engine starts before test-driving it.

---

### What is Regression Testing? 🔄
**Regression Testing** is **comprehensive** testing to ensure that **new code changes** (bug fixes, enhancements, new features) have **not broken existing functionality**.

**Goal**: Ensure **existing features** still work after code modifications.

**Analogy**: Like checking if all car features (AC, radio, windows, locks) still work after replacing the engine.

---

## Smoke Testing

### Characteristics
- ✅ **Scope**: Narrow - tests only critical paths
- ✅ **Duration**: Quick (15-30 minutes)
- ✅ **Frequency**: After every build
- ✅ **Depth**: Shallow - surface-level checks
- ✅ **Purpose**: Verify build stability
- ✅ **Automation**: Highly automated
- ✅ **Test Cases**: 10-50 tests

### When to Run Smoke Tests
1. After receiving a new build from developers
2. Before starting full regression testing
3. After deploying to a new environment
4. Before handing off to QA team
5. In CI/CD pipeline (after each commit)

### Example: E-Commerce Application Smoke Tests

```plaintext
Test Suite: E-Commerce Smoke Tests (20 tests, ~15 minutes)

1. User Authentication
   ✓ Navigate to login page
   ✓ Login with valid credentials
   ✓ Verify user dashboard loads

2. Product Browsing
   ✓ Homepage loads with product categories
   ✓ Search for product "laptop"
   ✓ Product listing page displays results

3. Shopping Cart
   ✓ Add product to cart
   ✓ Cart icon shows item count
   ✓ View cart page

4. Checkout (Critical Path)
   ✓ Click "Proceed to Checkout"
   ✓ Shipping address form loads
   ✓ Payment page accessible

5. Order Placement (End-to-End)
   ✓ Complete checkout process
   ✓ Order confirmation page displays
   ✓ Order ID generated

6. Basic Navigation
   ✓ Access "My Orders" page
   ✓ Logout functionality works
   ✓ Return to homepage
```

**Result**: If ANY of these tests fail → **Build is REJECTED**, no further testing needed.

---

## Regression Testing

### Characteristics
- ✅ **Scope**: Broad - tests entire application
- ✅ **Duration**: Long (hours to days)
- ✅ **Frequency**: After code changes, before release
- ✅ **Depth**: Deep - comprehensive validation
- ✅ **Purpose**: Ensure no breaking changes
- ✅ **Automation**: Partially automated
- ✅ **Test Cases**: 100-1000+ tests

### When to Run Regression Tests
1. After bug fixes
2. After new feature implementation
3. After code refactoring
4. Before major releases
5. After third-party library updates
6. When modifying shared/core modules

### Types of Regression Testing

#### 1. **Complete Regression**
- Re-run ALL test cases
- Used for major releases
- Most time-consuming

#### 2. **Partial Regression**
- Test affected modules + related features
- Used after bug fixes
- Faster than complete

#### 3. **Unit Regression**
- Test specific code units
- Used during development
- Fastest

---

## Real-World Examples

### Example 1: Medical Residency Application (Your Current Project)

#### **Smoke Tests** (Critical Path - 15 tests)
```plaintext
Suite: med_residency_smoke

1. Application Access
   ✓ Navigate to application URL
   ✓ Login page loads
   ✓ Login with credentials

2. Form Accessibility
   ✓ Personal Information section visible
   ✓ Education section visible
   ✓ Experience section visible

3. Data Entry (Happy Path)
   ✓ Fill First Name: "John"
   ✓ Fill Last Name: "Doe"
   ✓ Fill Email: "john@test.com"
   ✓ Fill SSN: "123-45-6789" (verify blurred)
   ✓ Select Country: "United States"
   ✓ Select State: "California"
   ✓ Select City: "San Francisco"

4. Form Submission
   ✓ Click "Submit Application"
   ✓ Confirmation page displays
```

**Duration**: ~5 minutes
**Purpose**: Verify form is accessible and submittable

---

#### **Regression Tests** (Comprehensive - 150+ tests)
```plaintext
Suite: med_residency_regression

1. Personal Information (25 tests)
   ✓ First name accepts alphabets
   ✓ First name rejects numbers
   ✓ First name rejects special characters
   ✓ First name max length validation
   ✓ First name required field validation
   ✓ Last name accepts alphabets
   ✓ Last name rejects numbers
   ✓ Email format validation
   ✓ Email domain validation
   ✓ Email uniqueness check
   ✓ Phone number format validation
   ✓ SSN format validation (XXX-XX-XXXX)
   ✓ SSN auto-masking in UI
   ✓ SSN blurring in screenshots
   ✓ Date of birth date picker
   ✓ Date of birth min age validation (must be 18+)
   ✓ Date of birth max age validation
   ✓ Gender dropdown options
   ✓ NRMP ID format validation
   ✓ NRMP ID masking in screenshots
   ... (5 more personal info tests)

2. Address Section (30 tests)
   ✓ Country dropdown loads all countries
   ✓ Country selection triggers state load
   ✓ State dropdown populated based on country
   ✓ State selection triggers city load
   ✓ City dropdown populated based on state
   ✓ City cascading dependency test
   ✓ ZIP code format validation (US: 12345)
   ✓ ZIP code format validation (Canada: A1A 1A1)
   ✓ Address line 1 required field
   ✓ Address line 2 optional field
   ✓ Address line max length
   ✓ Address special characters allowed
   ✓ PO Box address handling
   ✓ International address format
   ... (16 more address tests)

3. Education Section (35 tests)
   ✓ Medical school name required
   ✓ Medical school autocomplete
   ✓ Graduation year dropdown range
   ✓ Graduation year future date validation
   ✓ GPA format validation (0.00-4.00)
   ✓ GPA decimal places (2 max)
   ✓ Degree type dropdown
   ✓ Specialization multi-select
   ✓ Add multiple degrees functionality
   ✓ Remove degree functionality
   ✓ Degree reordering
   ✓ Transcript upload (PDF only)
   ✓ Transcript file size limit (5MB)
   ✓ Transcript virus scan
   ... (21 more education tests)

4. Languages (15 tests)
   ✓ Language multi-select opens
   ✓ Select English language
   ✓ Select Hindi language
   ✓ Select Spanish language
   ✓ Language tags display correctly
   ✓ Remove language tag (click X)
   ✓ Language proficiency levels
   ✓ Native language indicator
   ✓ Minimum 1 language required
   ✓ Maximum 10 languages allowed
   ✓ Duplicate language prevention
   ✓ Language search/filter
   ... (3 more language tests)

5. Error Handling (20 tests)
   ✓ Submit empty form → all required field errors
   ✓ Invalid email → email format error
   ✓ Invalid SSN → SSN format error
   ✓ Future date of birth → age validation error
   ✓ Network timeout handling
   ✓ Server 500 error handling
   ✓ Session timeout redirect
   ✓ Concurrent edit detection
   ✓ Data loss prevention (unsaved changes)
   ... (11 more error tests)

6. Security Tests (15 tests)
   ✓ SSN masked in DOM (*********789)
   ✓ SSN blurred in screenshots
   ✓ NRMP ID masked in DOM
   ✓ NRMP ID blurred in screenshots
   ✓ Password field type="password"
   ✓ XSS injection prevention
   ✓ SQL injection prevention
   ✓ CSRF token validation
   ... (7 more security tests)

7. Browser Compatibility (10 tests)
   ✓ Chrome latest - all features work
   ✓ Firefox latest - all features work
   ✓ Safari latest - all features work
   ✓ Edge latest - all features work
   ✓ Mobile Chrome - responsive design
   ✓ Mobile Safari - responsive design
   ... (4 more browser tests)
```

**Duration**: ~2 hours
**Purpose**: Ensure ALL functionality works after code changes

---

### Example 2: Banking Application

#### **Smoke Tests** (12 tests, ~10 minutes)
```plaintext
1. Login & Authentication
   ✓ Navigate to login page
   ✓ Login with valid credentials
   ✓ Dashboard loads with account balance

2. View Account
   ✓ Account summary displays
   ✓ Recent transactions visible

3. Transfer Money (Critical)
   ✓ Navigate to transfer page
   ✓ Enter transfer details
   ✓ Confirm transfer
   ✓ Success message displays

4. Logout
   ✓ Logout successful
   ✓ Redirected to login
   ✓ Session cleared
```

---

#### **Regression Tests** (200+ tests, ~4 hours)
```plaintext
1. Account Management (40 tests)
   ✓ View checking account
   ✓ View savings account
   ✓ View credit card account
   ✓ View loan account
   ✓ Account balance accuracy
   ✓ Interest calculation
   ✓ Account statement download (PDF)
   ✓ Account statement email
   ✓ Account nickname edit
   ✓ Account alerts configuration
   ... (30 more)

2. Fund Transfers (50 tests)
   ✓ Transfer to own account
   ✓ Transfer to beneficiary (saved)
   ✓ Transfer to new beneficiary
   ✓ International transfer (SWIFT)
   ✓ Transfer amount validation (min: $1)
   ✓ Transfer amount validation (max: daily limit)
   ✓ Insufficient funds error
   ✓ Transfer confirmation OTP
   ✓ Transfer receipt generation
   ✓ Transfer history tracking
   ✓ Scheduled transfer (future date)
   ✓ Recurring transfer setup
   ✓ Transfer cancellation
   ... (37 more)

3. Bill Payments (35 tests)
   ✓ Pay electricity bill
   ✓ Pay water bill
   ✓ Pay credit card bill
   ✓ Pay phone bill
   ✓ Pay internet bill
   ✓ Biller autocomplete
   ✓ Bill amount pre-fill
   ✓ Payment confirmation
   ✓ Payment receipt
   ✓ Payment failure handling
   ... (25 more)

4. Security Tests (40 tests)
   ✓ Login with wrong password (3 attempts → lock)
   ✓ Session timeout (15 minutes)
   ✓ Concurrent login prevention
   ✓ Two-factor authentication
   ✓ Biometric login (mobile)
   ✓ Account number masking (****1234)
   ✓ Transaction OTP validation
   ✓ Password strength validation
   ✓ Password change flow
   ✓ Forgot password flow
   ... (30 more)

5. Transaction History (20 tests)
   ✓ View last 30 days transactions
   ✓ Filter by date range
   ✓ Filter by transaction type
   ✓ Filter by amount range
   ✓ Search by description
   ✓ Export to CSV
   ✓ Export to PDF
   ✓ Pagination (50 per page)
   ... (12 more)
```

---

## Key Differences Table

| **Aspect** | **Smoke Testing** | **Regression Testing** |
|-----------|------------------|----------------------|
| **Purpose** | Verify build stability | Ensure no breaking changes |
| **Scope** | Critical paths only | Entire application |
| **Test Cases** | 10-50 | 100-1000+ |
| **Duration** | 15-30 minutes | Hours to days |
| **Frequency** | After every build | After code changes |
| **Depth** | Shallow (surface) | Deep (comprehensive) |
| **Automation** | 100% automated | 70-90% automated |
| **Blocking** | Yes (blocks QA) | No (doesn't block deployment) |
| **Execution** | CI/CD pipeline | Scheduled/On-demand |
| **Pass Criteria** | 100% pass required | 95%+ pass acceptable |

---

## Implementation in AI Testing Suite

### Test Type Configuration

#### **Backend Model Update** (`api_server.py`)
```python
class TextGenerateRequest(BaseModel):
    url: str
    testName: str
    description: str
    instructions: str
    expectedResult: str
    testType: str = "smoke"  # NEW: "smoke" or "regression"
    config: ConfigModel
```

#### **Frontend Sidebar** (React)
```jsx
<div className="test-type-selector">
  <label>Test Type</label>
  <select value={testType} onChange={(e) => setTestType(e.target.value)}>
    <option value="smoke">🔥 Smoke Testing</option>
    <option value="regression">🔄 Regression Testing</option>
  </select>
</div>
```

---

## Smoke vs Regression - When to Use What?

### Use **Smoke Testing** when:
1. ✅ You receive a new build from developers
2. ✅ You want quick feedback (< 30 minutes)
3. ✅ You need to verify critical functionality
4. ✅ Build is unstable and crashes frequently
5. ✅ Running in CI/CD after each commit
6. ✅ Before starting full QA cycle

### Use **Regression Testing** when:
1. ✅ Code changes have been made (bug fixes, new features)
2. ✅ Before releasing to production
3. ✅ After major refactoring
4. ✅ After third-party library updates
5. ✅ You have time for comprehensive testing
6. ✅ Verifying existing features still work

---

## Best Practices

### Smoke Testing Best Practices
1. Keep test count small (10-50 tests max)
2. Test only critical user journeys
3. Run on every build
4. Automate 100%
5. Fail fast (stop on first failure)
6. Use headless browsers for speed
7. Integrate with CI/CD

### Regression Testing Best Practices
1. Maintain comprehensive test suite (100+ tests)
2. Prioritize tests by risk/impact
3. Use test categorization (P0, P1, P2)
4. Run selective regression (affected areas)
5. Update tests when requirements change
6. Track test coverage metrics
7. Use data-driven testing for variations

---

## Example Test Categorization

### **P0 - Critical (Smoke Tests)**
- Login/Logout
- Payment processing
- Data submission
- Critical user flows

### **P1 - High Priority (Regression)**
- Form validations
- Error handling
- Navigation flows
- Data integrity

### **P2 - Medium Priority (Regression)**
- UI/UX validations
- Browser compatibility
- Performance tests
- Accessibility

### **P3 - Low Priority (Extended Regression)**
- Edge cases
- Rare scenarios
- Cosmetic issues
- Nice-to-have features

---

## Conclusion

**Smoke Testing** = Quick health check (Is it alive?)
**Regression Testing** = Comprehensive examination (Does everything still work?)

Both are essential for quality software delivery!

---

**Last Updated**: 2025-12-16
**Version**: 1.0
**Author**: AI Testing Suite Team
