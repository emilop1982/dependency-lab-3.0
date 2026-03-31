# Session Tracker - Testing Checklist
**Created:** 2026-03-27
**Component:** AI Reports v2.0 - Session Tracker (Frontend)

---

## ✅ Automated Verification (COMPLETED)

- ✅ `session-tracker.js` exists (17 KB)
- ✅ Script tag present in dashboard (line 659)
- ✅ 6 tracking integrations found:
  - Correlation Analysis (line 4305)
  - SDI Interactive Map (line 5438)
  - Econometric Model (line 7241)
  - Network Analysis (line 7910)
  - Bilateral Trade (line 7987)
  - SMC Analysis (line 12797)
- ✅ `refreshSessionSummary()` function defined (line 11881)
- ✅ `clearAnalysisSession()` function defined (line 11908)
- ✅ Auto-refresh integrated in `switchTab()` (line 4944)
- ✅ Session Summary panel HTML present (lines 3589-3654)
- ✅ All UI elements have correct IDs

---

## 📋 Manual Testing Checklist

### 1. Initial Load Test
**Open:** `dashboard-with-ai-reports.html` in browser

**Check Console:**
```
✅ Should see:
📊 Analysis Session Tracker initialized
   Session ID: session_1234567890_abc123
   Total interactions loaded: 0
ℹ️  Type "analysisSession.printSummary()" in console to see session details
```

**Action:**
- Type `analysisSession.printSummary()` in browser console
- Should show session summary with 0 interactions

---

### 2. SDI Interactive Map Tracking

**Steps:**
1. Go to **SDI Interactive Map** tab
2. Select year **2023**
3. Click on **3 different countries** on the map
4. Open browser console
5. Type: `analysisSession.interactions.sdi`

**Expected:**
```javascript
✅ Should see 3 entries:
[
  {
    timestamp: 1234567890,
    country: "Argentina",
    year: 2023,
    sdiScore: 0.45,
    components: { ch: null, esr: null, smc: null }
  },
  // ... 2 more countries
]
```

---

### 3. SMC Analysis Tracking

**Steps:**
1. Go to **SMC Analysis** tab
2. Select year **2023**
3. Click **Show Analysis**
4. Wait for data to load
5. Type in console: `analysisSession.interactions.smc`

**Expected:**
```javascript
✅ Should see 1 entry:
[
  {
    timestamp: 1234567890,
    year: 2023,
    countries: ["Argentina", "Brazil", "China", ...],
    data: {
      smcIndex: 0.67,
      kaopen: 0.82,
      cbi: 0.54,
      fdiRegulation: 0.71,
      countriesCount: 150
    }
  }
]
```

---

### 4. Correlation Analysis Tracking

**Steps:**
1. Go to **Correlations** tab
2. Select variables: **SDI**, **GDP_pc**, **Inequality**
3. Set year range: **2000-2023**
4. Click **Generate Correlation Matrix**
5. Type in console: `analysisSession.interactions.correlations`

**Expected:**
```javascript
✅ Should see 1 entry with:
- variables: ["SDI", "GDP_pc", "Inequality"]
- matrix: { ... correlation values ... }
- year: 2023
```

---

### 5. Econometric Model Tracking

**Steps:**
1. Go to **Econometric Analysis** tab
2. Set:
   - Model: **OLS (Direct Effect)**
   - Dependent: **SDI**
   - Independent: **GDP_pc**, **FDI**
   - Year: **2020**
3. Click **Run Model**
4. Type in console: `analysisSession.interactions.econometric`

**Expected:**
```javascript
✅ Should see 1 entry with:
- modelType: "ols-direct"
- dependentVariable: "SDI"
- independentVariables: ["GDP_pc", "FDI"]
- results: { rSquared, coefficients, pValues, ... }
```

---

### 6. Network Analysis Tracking

**Steps:**
1. Go to **Network Analysis** tab
2. Select:
   - Year: **2020**
   - Technology: **High Technology**
3. Click **Build Network**
4. Type in console: `analysisSession.interactions.network`

**Expected:**
```javascript
✅ Should see 1 entry with:
- year: 2020
- techCategory: "High Technology"
- stats: { nodes: 150, edges: 2340, density: 0.21, avgDegree: 31.2 }
- communities: { ... }
```

---

### 7. Bilateral Trade Tracking

**Steps:**
1. Go to **Bilateral Trade** tab
2. Select:
   - Country 1: **China**
   - Country 2: **United States**
   - Year: **2020**
3. Click **Analyze Trade**
4. Type in console: `analysisSession.interactions.bilateralTrade`

**Expected:**
```javascript
✅ Should see 1 entry with:
- country1: "China"
- country2: "United States"
- year: 2020
- exports: 450000
- imports: 125000
- balance: 325000
```

---

### 8. Session Summary Panel Test

**Steps:**
1. After completing steps 2-7 above (6 analyses)
2. Go to **AI Reports** tab
3. Look at **"Your Analysis Session"** panel

**Expected:**
```
✅ Should show:
Total Interactions: 6+
Session Duration: X min
Countries Explored: 3+
Years Analyzed: 2+

Breakdown:
✅ SDI Analyses: 3
✅ SMC Analyses: 1
✅ Correlations: 1
✅ Econometric: 1
✅ Network: 1
✅ Bilateral Trade: 1
```

---

### 9. Session Summary Auto-Refresh Test

**Steps:**
1. Go to **SDI Interactive Map** tab
2. Click on a new country
3. Switch to **AI Reports** tab

**Expected:**
```
✅ Console should show:
✅ Session summary refreshed

✅ Session Summary panel should auto-update:
- Total Interactions should increase by 1
- SDI Analyses should increase by 1
```

---

### 10. Refresh Button Test

**Steps:**
1. In **AI Reports** tab
2. Click **🔄 Refresh Summary** button

**Expected:**
```
✅ Console should show:
✅ Session summary refreshed

✅ Session Summary panel should update with latest data
```

---

### 11. Clear Session Test

**Steps:**
1. In **AI Reports** tab
2. Click **🗑️ Clear Session** button
3. Confirm the alert

**Expected:**
```
✅ Should see browser confirm dialog:
"Clear your analysis session? This will remove all tracked interactions."

✅ After confirming:
- Alert: "✅ Session cleared"
- Console: "🗑️ Session cleared"
- Session Summary panel should show all zeros:
  - Total Interactions: 0
  - Duration: 0 min
  - Countries: 0
  - Years: 0
  - All breakdown counts: 0
```

---

### 12. Session Persistence Test

**Steps:**
1. Complete 2-3 analyses (SDI, SMC, etc.)
2. Check session summary shows interactions
3. Refresh the browser page (F5)
4. Check browser console

**Expected:**
```
✅ Console should show:
📊 Analysis Session Tracker initialized
   Session ID: session_1234567890_abc123  (SAME ID)
   Total interactions loaded: 3  (NOT 0!)

✅ Session data should persist across page refreshes
```

---

### 13. Context Extraction Test

**Steps:**
1. Complete 5+ analyses across different countries/years
2. Open browser console
3. Type: `analysisSession.getAnalysisContext()`

**Expected:**
```javascript
✅ Should return complete context object:
{
  sessionId: "session_...",
  sessionDuration: 450000,  // milliseconds
  totalInteractions: 6,
  sdiAnalyses: [...],
  smcAnalyses: [...],
  correlations: [...],
  econometricModels: [...],
  networkAnalyses: [...],
  bilateralTrade: [...],
  focusedCountries: [
    { country: "Argentina", count: 3 },
    { country: "Brazil", count: 2 },
    ...
  ],
  focusedYears: [2023, 2020, 2015],
  keyVariables: [
    { variable: "SDI", count: 4 },
    { variable: "GDP_pc", count: 2 },
    ...
  ]
}
```

---

## 🎯 Success Criteria

All 13 tests should pass:
- ✅ Session tracker loads without errors
- ✅ All 6 analysis types track correctly
- ✅ Session summary displays accurately
- ✅ Auto-refresh works when switching tabs
- ✅ Manual refresh button works
- ✅ Clear session resets all data
- ✅ Session persists across page refreshes
- ✅ Context extraction provides complete data

---

## 🐛 Common Issues

### Issue: "analysisSession is not defined"
**Solution:** Check that `session-tracker.js` is loaded before dashboard scripts

### Issue: Session summary shows all zeros
**Solution:** Click "Refresh Summary" button or switch to another tab and back

### Issue: Session clears after page refresh
**Solution:** Check browser allows sessionStorage (not in private mode)

### Issue: Tracking not working for specific analysis
**Solution:** Check browser console for errors, verify tracking code is present

---

## 📝 Next Steps After Testing

Once all tests pass:
1. ✅ Session Tracker implementation complete (Session 1)
2. 🔜 Proceed to **Session 2**: Results Cache Service (Backend)
3. 🔜 Proceed to **Session 3**: Theoretical RAG System
4. 🔜 Proceed to **Session 4**: Report Generator improvements

---

**Testing Status:** Ready for manual testing
**Automated Checks:** ✅ All passed
**Manual Testing:** Pending user verification
