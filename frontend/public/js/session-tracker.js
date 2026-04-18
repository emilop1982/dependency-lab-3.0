// ============================================================================
// SESSION TRACKER - AI Reports v2.0
// ============================================================================
// Purpose: Track all user interactions across the dashboard for context-aware
//          AI report generation
// Created: 2026-03-27
// ============================================================================

class AnalysisSession {
    constructor() {
        this.sessionId = this.getOrCreateSessionId();
        this.interactions = this.loadInteractions();
        console.log('📊 Analysis Session Tracker initialized');
        console.log('   Session ID:', this.sessionId);
        console.log('   Total interactions loaded:', this.getTotalInteractions());
    }

    // ========================================================================
    // Session ID Management
    // ========================================================================

    getOrCreateSessionId() {
        let id = localStorage.getItem('sessionId');
        if (!id) {
            id = 'session_' + Date.now() + '_' + Math.random().toString(36).substring(7);
            localStorage.setItem('sessionId', id);
        }
        return id;
    }

    // ========================================================================
    // Tracking Methods - Core Analyses
    // ========================================================================

    /**
     * Track SDI Interactive Map analysis
     * @param {string} country - Country name
     * @param {number} year - Analysis year
     * @param {number} sdiScore - Overall SDI score
     * @param {object} components - Component scores {ch, esr, smc}
     */
    trackSDIAnalysis(country, year, sdiScore, components) {
        this.interactions.sdi.push({
            timestamp: Date.now(),
            country: country,
            year: year,
            sdiScore: sdiScore,
            components: components
        });
        this.save();
        console.log('✅ Tracked SDI analysis:', country, year);
    }

    /**
     * Track SMC (State Monetary Capacity) analysis
     * @param {number} year - Analysis year
     * @param {array} countries - List of countries analyzed
     * @param {object} smcData - SMC data (kaopen, cbi, fdiReg, etc.)
     */
    trackSMCAnalysis(year, countries, smcData) {
        this.interactions.smc.push({
            timestamp: Date.now(),
            year: year,
            countries: countries,
            data: smcData
        });
        this.save();
        console.log('✅ Tracked SMC analysis:', year);
    }

    /**
     * Track SRO (Social Reproduction Outcomes) analysis
     * @param {string} country - Country name
     * @param {number} year - Analysis year
     * @param {object} sroData - SRO data with 4 levels
     */
    trackSROAnalysis(country, year, sroData) {
        this.interactions.sro.push({
            timestamp: Date.now(),
            country: country,
            year: year,
            data: sroData
        });
        this.save();
        console.log('✅ Tracked SRO analysis:', country, year);
    }

    // ========================================================================
    // Tracking Methods - Statistical Analyses
    // ========================================================================

    /**
     * Track Correlation Analysis
     * @param {array} variables - List of variables analyzed
     * @param {object} correlationMatrix - Correlation matrix results
     * @param {number} year - Analysis year
     */
    trackCorrelationAnalysis(variables, correlationMatrix, year) {
        this.interactions.correlations.push({
            timestamp: Date.now(),
            variables: variables,
            matrix: correlationMatrix,
            year: year
        });
        this.save();
        console.log('✅ Tracked correlation analysis:', variables.join(', '));
    }

    /**
     * Track Econometric Model
     * @param {string} modelType - Type of model (e.g., 'ols-direct', 'fixed-effects')
     * @param {string} depVar - Dependent variable
     * @param {array} indVars - Independent variables
     * @param {object} results - Model results (coefficients, R², p-values)
     */
    trackEconometricModel(modelType, depVar, indVars, results) {
        this.interactions.econometric.push({
            timestamp: Date.now(),
            modelType: modelType,
            dependentVariable: depVar,
            independentVariables: indVars,
            results: results
        });
        this.save();
        console.log('✅ Tracked econometric model:', modelType, `(${depVar} ~ ${indVars.join(' + ')})`);
    }

    // ========================================================================
    // Tracking Methods - Network & Trade
    // ========================================================================

    /**
     * Track Network Analysis
     * @param {number} year - Analysis year
     * @param {string} techCategory - Technology category
     * @param {object} networkStats - Network statistics (nodes, edges, density, etc.)
     * @param {object} communities - Community detection results
     */
    trackNetworkAnalysis(year, techCategory, networkStats, communities) {
        this.interactions.network.push({
            timestamp: Date.now(),
            year: year,
            techCategory: techCategory,
            stats: networkStats,
            communities: communities
        });
        this.save();
        console.log('✅ Tracked network analysis:', year, techCategory);
    }

    /**
     * Track Bilateral Trade Analysis
     * @param {string} country1 - First country
     * @param {string} country2 - Second country
     * @param {number} year - Analysis year
     * @param {number} exports - Export value (millions USD)
     * @param {number} imports - Import value (millions USD)
     * @param {number} balance - Trade balance (millions USD)
     */
    trackBilateralTrade(country1, country2, year, exports, imports, balance) {
        this.interactions.bilateralTrade.push({
            timestamp: Date.now(),
            country1: country1,
            country2: country2,
            year: year,
            exports: exports,
            imports: imports,
            balance: balance
        });
        this.save();
        console.log('✅ Tracked bilateral trade:', country1, '↔', country2, year);
    }

    // ========================================================================
    // Tracking Methods - Future Modules
    // ========================================================================

    /**
     * Track State-class Analysis (Future module)
     * @param {string} country - Country name
     * @param {number} year - Analysis year
     * @param {object} stateClassData - State-class analysis data
     */
    trackStateClassAnalysis(country, year, stateClassData) {
        this.interactions.stateClass.push({
            timestamp: Date.now(),
            country: country,
            year: year,
            data: stateClassData
        });
        this.save();
        console.log('✅ Tracked state-class analysis:', country, year);
    }

    /**
     * Track Delinking Analysis (Future module)
     * @param {string} country - Country name
     * @param {number} year - Analysis year
     * @param {object} delinkingData - Delinking analysis data
     */
    trackDelinkingAnalysis(country, year, delinkingData) {
        this.interactions.delinking.push({
            timestamp: Date.now(),
            country: country,
            year: year,
            data: delinkingData
        });
        this.save();
        console.log('✅ Tracked delinking analysis:', country, year);
    }

    // ========================================================================
    // Context Extraction
    // ========================================================================

    /**
     * Get complete analysis context for AI Report generation
     * @returns {object} Complete session context
     */
    getAnalysisContext() {
        return {
            sessionId: this.sessionId,
            sessionDuration: Date.now() - this.interactions.sessionStart,
            totalInteractions: this.getTotalInteractions(),
            sdiAnalyses: this.interactions.sdi,
            smcAnalyses: this.interactions.smc,
            sroAnalyses: this.interactions.sro,
            correlations: this.interactions.correlations,
            econometricModels: this.interactions.econometric,
            networkAnalyses: this.interactions.network,
            bilateralTrade: this.interactions.bilateralTrade,
            stateClassAnalyses: this.interactions.stateClass,
            delinkingAnalyses: this.interactions.delinking,
            focusedCountries: this.extractFocusedCountries(),
            focusedYears: this.extractFocusedYears(),
            keyVariables: this.extractKeyVariables()
        };
    }

    /**
     * Get total number of interactions
     * @returns {number} Total interaction count
     */
    getTotalInteractions() {
        return this.interactions.sdi.length +
               this.interactions.smc.length +
               this.interactions.sro.length +
               this.interactions.correlations.length +
               this.interactions.econometric.length +
               this.interactions.network.length +
               this.interactions.bilateralTrade.length +
               this.interactions.stateClass.length +
               this.interactions.delinking.length;
    }

    // ========================================================================
    // Pattern Extraction
    // ========================================================================

    /**
     * Extract most frequently explored countries
     * @returns {array} Sorted list of {country, count}
     */
    extractFocusedCountries() {
        const countryCounts = {};

        // Count from SDI
        this.interactions.sdi.forEach(a => {
            countryCounts[a.country] = (countryCounts[a.country] || 0) + 1;
        });

        // Count from SMC
        this.interactions.smc.forEach(a => {
            if (a.countries) {
                a.countries.forEach(c => {
                    countryCounts[c] = (countryCounts[c] || 0) + 1;
                });
            }
        });

        // Count from SRO
        this.interactions.sro.forEach(a => {
            countryCounts[a.country] = (countryCounts[a.country] || 0) + 1;
        });

        // Count from bilateral trade
        this.interactions.bilateralTrade.forEach(a => {
            countryCounts[a.country1] = (countryCounts[a.country1] || 0) + 1;
            countryCounts[a.country2] = (countryCounts[a.country2] || 0) + 1;
        });

        return Object.entries(countryCounts)
            .sort((a, b) => b[1] - a[1])
            .map(([country, count]) => ({ country, count }));
    }

    /**
     * Extract years analyzed
     * @returns {array} Sorted list of unique years (descending)
     */
    extractFocusedYears() {
        const years = new Set();

        this.interactions.sdi.forEach(a => years.add(a.year));
        this.interactions.smc.forEach(a => years.add(a.year));
        this.interactions.sro.forEach(a => years.add(a.year));
        this.interactions.network.forEach(a => years.add(a.year));
        this.interactions.bilateralTrade.forEach(a => years.add(a.year));

        return Array.from(years).sort((a, b) => b - a);
    }

    /**
     * Extract most frequently used variables
     * @returns {array} Sorted list of {variable, count}
     */
    extractKeyVariables() {
        const varCounts = {};

        // Count from correlations
        this.interactions.correlations.forEach(c => {
            c.variables.forEach(v => {
                varCounts[v] = (varCounts[v] || 0) + 1;
            });
        });

        // Count from econometric
        this.interactions.econometric.forEach(e => {
            varCounts[e.dependentVariable] = (varCounts[e.dependentVariable] || 0) + 1;
            e.independentVariables.forEach(v => {
                varCounts[v] = (varCounts[v] || 0) + 1;
            });
        });

        return Object.entries(varCounts)
            .sort((a, b) => b[1] - a[1])
            .map(([variable, count]) => ({ variable, count }));
    }

    // ========================================================================
    // Session Summary for Display
    // ========================================================================

    /**
     * Get session summary for UI display
     * @returns {object} Formatted session summary
     */
    getSessionSummary() {
        const context = this.getAnalysisContext();
        const durationMinutes = Math.round(context.sessionDuration / 1000 / 60);

        return {
            sessionId: context.sessionId,
            duration: durationMinutes + ' min',
            totalInteractions: context.totalInteractions,
            topCountries: context.focusedCountries.slice(0, 5),
            yearsExplored: context.focusedYears,
            topVariables: context.keyVariables.slice(0, 10),
            breakdown: {
                sdi: this.interactions.sdi.length,
                smc: this.interactions.smc.length,
                sro: this.interactions.sro.length,
                correlations: this.interactions.correlations.length,
                econometric: this.interactions.econometric.length,
                network: this.interactions.network.length,
                bilateralTrade: this.interactions.bilateralTrade.length,
                stateClass: this.interactions.stateClass.length,
                delinking: this.interactions.delinking.length
            }
        };
    }

    // ========================================================================
    // Persistence
    // ========================================================================

    /**
     * Save interactions to sessionStorage
     */
    save() {
        sessionStorage.setItem('analysisSession', JSON.stringify(this.interactions));
    }

    /**
     * Load interactions from sessionStorage
     * @returns {object} Interactions object
     */
    loadInteractions() {
        const stored = sessionStorage.getItem('analysisSession');
        if (stored) {
            try {
                return JSON.parse(stored);
            } catch (e) {
                console.warn('Failed to parse stored session, starting fresh:', e);
            }
        }
        return {
            sessionStart: Date.now(),
            sdi: [],
            smc: [],
            sro: [],
            correlations: [],
            econometric: [],
            network: [],
            bilateralTrade: [],
            stateClass: [],
            delinking: []
        };
    }

    /**
     * Get all session data
     * @returns {object} All interactions
     */
    getSessionData() {
        return this.interactions;
    }

    /**
     * Clear session data
     */
    clearSession() {
        sessionStorage.removeItem('analysisSession');
        this.interactions = this.loadInteractions();
        console.log('🗑️ Session cleared');
    }

    // ========================================================================
    // Debugging
    // ========================================================================

    /**
     * Print session summary to console
     */
    printSummary() {
        const summary = this.getSessionSummary();
        console.log('═══════════════════════════════════════════');
        console.log('📊 ANALYSIS SESSION SUMMARY');
        console.log('═══════════════════════════════════════════');
        console.log('Session ID:', summary.sessionId);
        console.log('Duration:', summary.duration);
        console.log('Total Interactions:', summary.totalInteractions);
        console.log('\n📍 Top Countries:');
        summary.topCountries.forEach(c => console.log(`   ${c.country}: ${c.count}x`));
        console.log('\n📅 Years Explored:', summary.yearsExplored.join(', '));
        console.log('\n📊 Breakdown:');
        console.log('   SDI:', summary.breakdown.sdi);
        console.log('   SMC:', summary.breakdown.smc);
        console.log('   SRO:', summary.breakdown.sro);
        console.log('   Correlations:', summary.breakdown.correlations);
        console.log('   Econometric:', summary.breakdown.econometric);
        console.log('   Network:', summary.breakdown.network);
        console.log('   Bilateral Trade:', summary.breakdown.bilateralTrade);
        console.log('═══════════════════════════════════════════');
    }
}

// ============================================================================
// Global Instance
// ============================================================================

const analysisSession = new AnalysisSession();

// Make available in console for debugging
window.analysisSession = analysisSession;

console.log('ℹ️  Type "analysisSession.printSummary()" in console to see session details');
