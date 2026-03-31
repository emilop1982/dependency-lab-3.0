// AI Reports Integration - Source Loading & Real API
// ===================================================
// Note: API_URL is defined in the main HTML file

// Load available sources when reports tab is opened
async function loadAvailableAnalyses() {
    const container = document.getElementById('analysisTableContainer');

    container.innerHTML = `
        <div class="loading-overlay">
            <div class="loading-spinner"></div>
            <p>Loading available sources...</p>
        </div>
    `;

    try {
        const response = await fetch(`${API_URL}/Report/sources`, {
            method: 'GET',
            headers: {'Content-Type': 'application/json'}
        });

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const sources = await response.json();
        displaySourcesTable(sources);
    } catch (error) {
        console.error('Error loading sources:', error);
        container.innerHTML = `
            <div class="empty-state">
                <i class="fas fa-exclamation-triangle"></i>
                <p>Error loading sources: ${error.message}</p>
                <button class="btn btn-secondary btn-small" onclick="loadAvailableAnalyses()" style="margin-top: 1rem;">
                    <i class="fas fa-sync"></i> Retry
                </button>
            </div>
        `;
    }
}

function displaySourcesTable(sources) {
    const container = document.getElementById('analysisTableContainer');

    // Defensive validation - ensure sources object has expected structure
    if (!sources || typeof sources !== 'object') {
        container.innerHTML = `
            <div class="empty-state">
                <i class="fas fa-exclamation-triangle"></i>
                <p>Invalid sources data received</p>
                <button class="btn btn-secondary btn-small" onclick="loadAvailableAnalyses()" style="margin-top: 1rem;">
                    <i class="fas fa-sync"></i> Retry
                </button>
            </div>
        `;
        return;
    }

    // Ensure arrays exist with defaults (API returns PascalCase)
    const networkAnalyses = sources.NetworkAnalyses || sources.networkAnalyses || [];
    const sdiAnalyses = sources.SDIAnalyses || sources.sdiAnalyses || [];
    const econometricModels = sources.EconometricModels || sources.econometricModels || [];
    const literaturePapers = sources.LiteraturePapers || sources.literaturePapers || [];
    const totalSources = sources.TotalSources || sources.totalSources || 0;

    if (totalSources === 0) {
        container.innerHTML = `
            <div class="empty-state">
                <i class="fas fa-inbox"></i>
                <p>No sources available</p>
                <p style="font-size: 0.875rem; margin-top: 0.5rem;">Run some analyses or index literature first</p>
            </div>
        `;
        return;
    }

    let tableHTML = `
        <div style="margin-bottom: 1rem; padding: 1rem; background: rgba(59, 130, 246, 0.1); border-radius: 8px;">
            <strong>📊 Total Sources: ${totalSources}</strong>
            (${networkAnalyses.length} Network, ${sdiAnalyses.length} SDI,
            ${econometricModels.length} Econometric, ${literaturePapers.length} Literature)
            <br>
            <small style="color: #94a3b8;">Last scanned: ${formatDate(sources.ScannedAt || sources.scannedAt || new Date())}</small>
        </div>
        <table class="analysis-table">
            <thead>
                <tr>
                    <th style="width: 50px;">Select</th>
                    <th>Type</th>
                    <th>Name/Title</th>
                    <th>Details</th>
                    <th>Date</th>
                </tr>
            </thead>
            <tbody>
    `;

    // Add network analyses
    networkAnalyses.forEach(network => {
        tableHTML += `
            <tr>
                <td>
                    <input type="checkbox" class="analysis-checkbox"
                           data-type="Network" data-id="${network.id}">
                </td>
                <td>
                    <span class="analysis-type-badge analysis-type-network">Network</span>
                </td>
                <td style="font-weight: 500;">${network.name || network.id}</td>
                <td style="font-size: 0.85rem; color: #64748b;">
                    ${network.countryCount} countries, ${network.edgeCount} edges
                </td>
                <td>${formatDate(network.createdAt)}</td>
            </tr>
        `;
    });

    // Add SDI analyses
    sdiAnalyses.forEach(sdi => {
        tableHTML += `
            <tr>
                <td>
                    <input type="checkbox" class="analysis-checkbox"
                           data-type="SDI" data-id="${sdi.id}">
                </td>
                <td>
                    <span class="analysis-type-badge analysis-type-sdi">SDI</span>
                </td>
                <td style="font-weight: 500;">${sdi.name || sdi.id}</td>
                <td style="font-size: 0.85rem; color: #64748b;">
                    ${sdi.countryCount} countries, Avg SDI: ${sdi.avgSDI ? sdi.avgSDI.toFixed(2) : 'N/A'}
                </td>
                <td>${formatDate(sdi.createdAt)}</td>
            </tr>
        `;
    });

    // Add econometric models
    econometricModels.forEach(model => {
        tableHTML += `
            <tr>
                <td>
                    <input type="checkbox" class="analysis-checkbox"
                           data-type="Econometric" data-id="${model.id}">
                </td>
                <td>
                    <span class="analysis-type-badge analysis-type-econometric">Econometric</span>
                </td>
                <td style="font-weight: 500;">${model.name || model.id}</td>
                <td style="font-size: 0.85rem; color: #64748b;">
                    ${model.modelType}, ${model.observations} obs, R²: ${model.rSquared ? model.rSquared.toFixed(3) : 'N/A'}
                </td>
                <td>${formatDate(model.createdAt)}</td>
            </tr>
        `;
    });

    // Group papers by CATEGORY and show categories instead of individual papers
    const categoriesMap = {};
    literaturePapers.forEach(paper => {
        const cat = paper.Category || paper.category || 'uncategorized';
        if (!categoriesMap[cat]) {
            categoriesMap[cat] = { name: cat, count: 0 };
        }
        categoriesMap[cat].count++;
    });

    const categories = Object.values(categoriesMap);
    categories.sort((a, b) => a.name.localeCompare(b.name));

    // Add literature CATEGORIES (not individual papers)
    categories.forEach(category => {
        const displayName = category.name
            .replace(/_/g, ' ')
            .replace(/\b\w/g, l => l.toUpperCase());

        tableHTML += `
            <tr>
                <td>
                    <input type="checkbox" class="analysis-checkbox"
                           data-type="LiteratureCategory" data-id="${category.name}">
                </td>
                <td>
                    <span class="analysis-type-badge analysis-type-literature">Literature</span>
                </td>
                <td style="font-weight: 500;">${displayName}</td>
                <td style="font-size: 0.85rem; color: #64748b;">
                    ${category.count} academic papers
                </td>
                <td style="text-align: center; font-weight: 600; color: #3b82f6;">
                    ${category.count}
                </td>
            </tr>
        `;
    });

    tableHTML += `
            </tbody>
        </table>
    `;

    container.innerHTML = tableHTML;
}

function refreshAnalysesList() {
    loadAvailableAnalyses();
}

function clearAllAnalyses() {
    const checkboxes = document.querySelectorAll('.analysis-checkbox');
    checkboxes.forEach(cb => cb.checked = false);
}

function getSelectedAnalyses() {
    const checkboxes = document.querySelectorAll('.analysis-checkbox:checked');
    return Array.from(checkboxes).map(cb => ({
        type: cb.getAttribute('data-type'),
        id: cb.getAttribute('data-id')
    }));
}

function formatDate(dateString) {
    if (!dateString) return 'N/A';
    const date = new Date(dateString);
    return date.toLocaleDateString() + ' ' + date.toLocaleTimeString();
}
