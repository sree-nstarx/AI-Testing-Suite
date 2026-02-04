# Download Ollama Model - Quick Guide

## Why You See "0 Models Available"

**Reason:** Ollama is running, but you haven't downloaded any models yet.

The "Recommended" list you see is just suggestions - you need to download at least one model to use Ollama.

---

## Currently Downloading

**Model:** `qwen2.5-coder:7b`
**Size:** 4.7 GB
**Time:** 5-15 minutes (depending on internet speed)

### Check Download Progress

```bash
# Monitor download in real-time
tail -f /tmp/claude/-home-skammakattu-Downloads-SmokeTest-Case-Scripts/tasks/b4a8167.output
```

**Or check Ollama status:**
```bash
# List downloaded models (will show when complete)
ollama list
```

---

## After Download Completes

### 1. Verify Model is Available

```bash
ollama list
```

**Expected Output:**
```
NAME                    ID              SIZE    MODIFIED
qwen2.5-coder:7b       60e05f210007    4.7 GB  2 minutes ago
```

---

### 2. Test Model Locally

```bash
ollama run qwen2.5-coder:7b "Write a Python hello world function"
```

**Expected:** Model generates Python code.

---

### 3. Refresh Frontend

1. **Open frontend:** http://localhost:3005
2. **Go to "Input Test Cases" tab**
3. **Configuration Panel:**
   - AI Provider: Select **"Ollama"**
   - Model dropdown will now show: **"qwen2.5-coder:7b"**

---

### 4. Generate Your First Test with Ollama

1. **Enter test details:**
   - Test Name: `My_First_Ollama_Test`
   - URL: `https://example.com`
   - Instructions: `Click login button, enter username, submit form`

2. **Click "Generate Test Case"**

3. **Wait 10-30 seconds** (local generation is slower than cloud APIs)

4. **Test appears in "Generated Tests" tab**

---

## Alternative: Download Smaller Model

If 4.7GB is too large, try a smaller model:

### Phi3.5 (2.6GB) - Lightweight
```bash
ollama pull phi3.5:latest
```

### CodeLlama (4GB) - Code-Focused
```bash
ollama pull codellama:7b-code
```

### DeepSeek Coder (4.3GB) - Code-Focused
```bash
ollama pull deepseek-coder:6.7b
```

---

## Model Comparison

| Model | Size | Best For | Speed |
|-------|------|----------|-------|
| **qwen2.5-coder:7b** | 4.7GB | Code generation | Medium |
| **phi3.5:latest** | 2.6GB | Quick testing | Fast |
| **codellama:7b-code** | 4GB | Code completion | Medium |
| **deepseek-coder:6.7b** | 4.3GB | Complex code | Slower |
| **mistral:7b-instruct** | 4.1GB | General purpose | Medium |

**Recommendation:** Start with `qwen2.5-coder:7b` - it's a good balance.

---

## Troubleshooting

### Download is slow or stuck

```bash
# Cancel download
pkill ollama

# Restart Ollama
ollama serve &

# Try again
ollama pull qwen2.5-coder:7b
```

---

### "Model not found" after download

```bash
# Verify download completed
ollama list

# If not listed, download again
ollama pull qwen2.5-coder:7b
```

---

### Frontend still shows "0 models"

```bash
# 1. Verify model is downloaded
ollama list

# 2. Check backend can see it
curl http://localhost:8005/api/ollama/models | python3 -m json.tool

# 3. Hard refresh frontend
# Chrome/Firefox: Ctrl+Shift+R (Windows/Linux) or Cmd+Shift+R (Mac)
```

---

### Backend shows empty models list

```bash
# Restart backend
pkill -f api_server.py
cd backend
source ../venv/bin/activate
python api_server.py --port=8005
```

---

## Check Download Status Right Now

Run this command to see current progress:

```bash
ollama list
```

**If you see the model listed:** ✅ Download complete!
**If you see empty list:** ⏳ Still downloading...

---

## What Happens After Download

### Backend Will Show:
```bash
curl http://localhost:8005/api/ollama/models
```

**Output:**
```json
{
    "success": true,
    "models": [
        "qwen2.5-coder:7b"  // ✅ Your model appears here
    ],
    "recommended": [...]
}
```

### Frontend Will Show:
- Configuration Panel → AI Provider: **Ollama** option available
- Model Dropdown: **qwen2.5-coder:7b** selectable

---

## Using Ollama vs Claude/Gemini

### Ollama (Local)
✅ **Free** - No API costs
✅ **Private** - Data stays on your machine
✅ **Offline** - Works without internet
✅ **Unlimited** - No rate limits
❌ **Slower** - 10-30 seconds per test
❌ **Quality** - Good but not as good as Claude

### Claude Sonnet 4.5 (Cloud)
✅ **Fast** - 3-10 seconds per test
✅ **Quality** - Excellent code generation
✅ **Reliable** - Always available
❌ **Costs money** - $3-15 per million tokens
❌ **Requires internet**
❌ **Data sent to cloud**

**Best Practice:**
- **Development/Testing:** Use Ollama (free)
- **Production:** Use Claude (better quality)

---

## Estimated Download Time

**Internet Speed → Download Time:**
- 100 Mbps: ~6 minutes
- 50 Mbps: ~12 minutes
- 25 Mbps: ~25 minutes
- 10 Mbps: ~60 minutes

**Model Size:** 4.7 GB

---

## Next Steps After Download

1. ✅ **Verify download:** `ollama list`
2. ✅ **Test model:** `ollama run qwen2.5-coder:7b "test"`
3. ✅ **Refresh frontend:** http://localhost:3005
4. ✅ **Select Ollama in dropdown**
5. ✅ **Generate a test for FREE!**

---

## Need Help?

### Check if download is complete:
```bash
ollama list
```

### Check download progress:
```bash
# In a new terminal
ollama ps
```

### Cancel and restart:
```bash
pkill ollama
ollama serve &
ollama pull qwen2.5-coder:7b
```

---

## Summary

**Current Status:** Model is downloading (4.7 GB)
**When Complete:** Frontend will show model in dropdown
**What To Do:** Wait for download, then refresh frontend

**Check progress:** `ollama list`
**ETA:** 5-15 minutes depending on internet speed

Once download completes, you'll have **free, unlimited, offline AI test generation!** 🎉
