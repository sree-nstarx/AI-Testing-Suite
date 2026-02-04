# 📝 How to Provide Credentials in CSV

The AI Testing Suite automatically extracts **URL**, **Username**, and **Password** from the **Pre conditions** column in your CSV file.

---

## ✅ **Supported Formats**

### Format 1: Simple (Recommended)
```csv
Pre conditions: URL: https://example.com Username: admin Password: pass123
```

### Format 2: With Labels
```csv
Pre conditions: URL: https://example.com, username: testuser, password: secret
```

### Format 3: Email as Username
```csv
Pre conditions: URL: https://example.com email: user@example.com password: mypass
```

### Format 4: Alternative Keywords
```csv
Pre conditions: URL: https://example.com user: admin123 pwd: test456
```

### Format 5: Natural Language
```csv
Pre conditions: Navigate to https://example.com with username admin and password test123
```

---

## 📋 **Example CSV File**

Create a CSV file like this:

```csv
S.No,Test Case Description,Pre conditions,Test case Steps,Expected Results
1,Login Test,"URL: https://qaverity.veritystream.cloud/SingleInstanceHUB/AUTOQA/userlogin Username: YourActualUsername Password: YourActualPassword","Enter username
Enter password
Click login button
Verify dashboard appears",User should be logged in successfully
```

**Replace**:
- `YourActualUsername` → Your real QA Verity username
- `YourActualPassword` → Your real QA Verity password

---

## 🔍 **What Gets Extracted**

The system looks for these patterns in **Pre conditions**:

### URL Extraction
- Looks for: `http://...` or `https://...`
- Example: `https://qaverity.veritystream.cloud/SingleInstanceHUB/AUTOQA/userlogin`

### Username Extraction
Looks for any of these keywords (case-insensitive):
- `username:`
- `user:`
- `login:`
- `email:`

**Examples that work**:
- `username: admin`
- `User: testuser`
- `LOGIN: myuser`
- `email: user@example.com`

### Password Extraction
Looks for any of these keywords (case-insensitive):
- `password:`
- `pwd:`
- `pass:`

**Examples that work**:
- `password: secret123`
- `PWD: mypass`
- `pass: test456`

---

## 📝 **Complete CSV Example for QA Verity**

```csv
S.No,Test Case Description,Pre conditions,Test case Steps,Expected Results
1,Login and Dashboard Test,"URL: https://qaverity.veritystream.cloud/SingleInstanceHUB/AUTOQA/userlogin
Username: admin@example.com
Password: YourPassword123","Navigate to login page
Enter username from preconditions
Enter password from preconditions
Click login button
Verify dashboard title
Verify main navigation menu",User successfully logged in and dashboard displayed with all elements
2,User Profile Test,"URL: https://qaverity.veritystream.cloud/SingleInstanceHUB/AUTOQA/userlogin
Username: admin@example.com
Password: YourPassword123","Login to application
Click on user profile icon
Verify user details displayed
Click edit profile
Verify edit form appears",User profile should be accessible and editable
```

---

## 🎯 **How It Works**

1. **You upload CSV** with credentials in "Pre conditions" column

2. **CSV Parser extracts**:
   ```python
   URL: https://qaverity.veritystream.cloud/...
   Username: admin@example.com
   Password: YourPassword123
   ```

3. **AI Service**:
   - Navigates to extracted URL
   - Captures login page screenshot
   - Detects login fields with ONE AI call
   - Generates .NET code with:
     ```csharp
     usernameField.SendKeys("admin@example.com");
     passwordField.SendKeys("YourPassword123");
     ```

4. **Generated .NET Test** includes full login sequence

---

## ✅ **Verification**

After uploading CSV, check the Streamlit UI - it should show:
- ✅ Parsed test cases
- ✅ Detected URL
- ✅ Username extracted
- ✅ Password extracted

---

## 🚨 **Important Security Note**

⚠️ **Do NOT commit CSV files with real passwords to Git!**

**Best Practice**:
1. Create `credentials_template.csv` with placeholders
2. Copy to `credentials.csv` (add to `.gitignore`)
3. Fill in real credentials
4. Upload `credentials.csv` in Streamlit UI

---

## 🧪 **Test Your CSV**

Use this simple test CSV to verify extraction works:

```csv
S.No,Test Case Description,Pre conditions,Test case Steps,Expected Results
1,Test Extraction,URL: https://google.com username: testuser password: testpass,Navigate to page,Should work
```

Upload this and check if the system extracts:
- URL: `https://google.com`
- Username: `testuser`
- Password: `testpass`

---

## 💡 **Tips**

1. **Use quotes** if values contain commas:
   ```csv
   Pre conditions,"URL: https://example.com, username: admin, password: pass,123"
   ```

2. **Multiline in Excel**:
   - Press `Alt+Enter` in Excel cell to add line breaks
   - Or use `\n` in plain text

3. **Special Characters**:
   - Avoid: `,` `;` `"` `'` `)` `]` in passwords
   - Or wrap the entire preconditions in quotes

4. **Testing**:
   - Start with a test account first
   - Verify extraction before using real credentials

---

## 🎉 **Ready to Use**

Your CSV parser is configured to automatically extract:
- ✅ URL from any `https://...` pattern
- ✅ Username from `username:`, `user:`, `login:`, `email:`
- ✅ Password from `password:`, `pwd:`, `pass:`

**Just upload your CSV with real credentials and the system handles the rest!** 🚀

---

*Credential Extraction Guide*
*AI Testing Suite v1.0*
