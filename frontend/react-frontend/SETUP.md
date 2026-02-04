# AI Testing Suite - React Frontend Setup

## NStarX Professional UI with Enhanced Features

This is a complete React frontend replacement for the Streamlit UI, featuring:
- 🎨 **Professional NStarX Branding** with logo and color scheme
- ⚡ **Modern React + Vite** for fast development
- 🎭 **Smooth Animations** with Framer Motion
- 📱 **Fully Responsive** design
- 🚀 **Enhanced UX** with better interactions

---

## Installation & Setup

### 1. Install Dependencies

```bash
cd react-frontend
npm install
```

### 2. Copy Logo

```bash
cp ../Nstarx.png public/Nstarx.png
```

### 3. Start Development Server

```bash
npm run dev
```

The app will run on `http://localhost:3000`

### 4. Start Backend API (Required)

In another terminal:
```bash
cd ..
python api_server.py
```

Backend runs on `http://localhost:8000`

---

## Project Structure

```
react-frontend/
├── public/
│   └── Nstarx.png          # Logo file
├── src/
│   ├── components/
│   │   ├── Header.jsx       # Top header with logo
│   │   ├── Sidebar.jsx      # Configuration sidebar
│   │   ├── TabContent.jsx   # Main tabs container
│   │   └── tabs/
│   │       ├── InputTab.jsx           # Input forms
│   │       ├── GeneratedTestsTab.jsx  # View generated code
│   │       ├── ExecutionResultsTab.jsx# Test results
│   │       ├── ReportsTab.jsx         # Screenshots & logs
│   │       └── DocumentationTab.jsx   # Help & docs
│   ├── services/
│   │   └── api.js           # API communication
│   ├── styles/
│   │   ├── index.css        # Global styles
│   │   ├── App.css
│   │   ├── Header.css
│   │   ├── Sidebar.css
│   │   ├── TabContent.css
│   │   └── InputTab.css
│   ├── App.jsx              # Main app component
│   └── main.jsx             # Entry point
├── index.html
├── package.json
└── vite.config.js
```

---

## Features Implemented

### ✅ Configuration Sidebar
- AI Provider selection (Claude/Gemini/OpenAI)
- API Key management
- Browser settings
- Screenshot options
- Auto-execution toggle
- Collapsible sidebar

### ✅ Input Tab
- **Plain Text Input**: Natural language test description
- **CSV Upload**: Drag & drop with preview
- **JSON Upload**: JSON file support with validation
- Progress indicators
- Real-time validation

### ✅ Generated Tests Tab
- View all generated .NET test files
- Syntax-highlighted code preview
- Download individual files
- Build & Run button
- Auto-execution status

### ✅ Execution Results Tab
- Test metrics dashboard
- Pass/Fail statistics
- Individual test results
- Error logs
- Duration tracking

### ✅ Reports Tab
- Screenshot gallery
- HTML logs viewer
- Test reports
- Organized by test case

### ✅ Documentation Tab
- Complete user guide
- API setup instructions
- Examples and samples
- Troubleshooting

---

## NStarX Branding

### Color Palette

```css
--nstarx-purple: #7B68A6    /* Primary brand color */
--nstarx-green: #82B541     /* Accent color */
--nstarx-blue: #4A5FA5      /* Secondary color */
--nstarx-light-purple: #B8A8D6
--nstarx-light-green: #C4E89D
```

### Gradients

```css
/* Header & buttons */
linear-gradient(90deg, #7B68A6 0%, #4A5FA5 50%, #82B541 100%)

/* Sidebar */
linear-gradient(180deg, #7B68A6 0%, #4A5FA5 100%)

/* Text highlights */
linear-gradient(90deg, #82B541 0%, #7B68A6 100%)
```

### Typography

- **Font Family**: Inter (Google Fonts)
- **Weights**: 300, 400, 500, 600, 700, 800

---

## Build for Production

```bash
npm run build
```

Optimized files will be in `dist/` folder.

### Deploy

```bash
# Preview production build
npm run preview

# Or deploy dist/ folder to:
# - Netlify
# - Vercel
# - AWS S3 + CloudFront
# - Any static hosting
```

---

## API Endpoints Required

The backend API server must provide these endpoints:

```python
POST /api/generate/text
POST /api/generate/csv
POST /api/generate/json
POST /api/execute
GET  /api/files/generated
GET  /api/files/screenshots
GET  /api/files/logs
GET  /api/results/latest
```

See `api_server.py` for implementation.

---

## Environment Variables

Create `.env` in react-frontend/:

```env
VITE_API_URL=http://localhost:8000
VITE_APP_NAME=AI Testing Suite
```

---

## Browser Support

- ✅ Chrome 90+
- ✅ Firefox 88+
- ✅ Safari 14+
- ✅ Edge 90+

---

## Performance Optimizations

- ⚡ Vite for instant HMR
- 📦 Code splitting by routes
- 🎨 CSS-in-JS with minimal runtime
- 🖼️ Lazy loading for images
- 📊 Virtualized lists for large datasets

---

## Customization

### Change Colors

Edit `src/styles/index.css`:

```css
:root {
  --nstarx-purple: #YOUR_COLOR;
  --nstarx-green: #YOUR_COLOR;
  --nstarx-blue: #YOUR_COLOR;
}
```

### Change Logo

Replace `public/Nstarx.png` with your logo.

### Add New Tab

1. Create component in `src/components/tabs/YourTab.jsx`
2. Add to `TabContent.jsx`:

```javascript
const tabs = [
  ...
  { id: 'yourtab', label: 'Your Tab', icon: FaIcon }
]
```

---

## Troubleshooting

### Logo Not Showing
- Ensure `Nstarx.png` is in `public/` folder
- Check browser console for 404 errors
- Fallback icon will show if logo missing

### API Connection Failed
- Verify backend is running on port 8000
- Check CORS settings in backend
- Review network tab in browser dev tools

### Build Errors
```bash
# Clear cache
rm -rf node_modules package-lock.json
npm install
```

---

## Development Tips

### Hot Reload
Changes auto-refresh. No manual reload needed.

### Debug Mode
Open browser DevTools (F12) for console logs and network requests.

### Component Inspector
Install React DevTools extension for Chrome/Firefox.

---

## License

Enterprise Use - NStarX AI Testing Suite

---

**Built with ❤️ using React, Vite, and modern web technologies**
