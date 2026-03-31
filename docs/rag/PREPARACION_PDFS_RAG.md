# 📚 Preparación PDFs para RAG System
**Para:** Sesión 3 - Theoretical RAG Implementation
**Fecha preparación:** 26/03/2026

---

## 📁 ESTRUCTURA DE CARPETAS

Crear la siguiente estructura en tu proyecto:

```
/Users/emiliano/Desktop/Dependency_Lab_3.0/data/rag/
├── theoretical/
│   ├── dependency_theory_core/
│   │   ├── gunder_frank_1967.pdf
│   │   ├── cardoso_faletto_1979.pdf
│   │   ├── amin_1974.pdf
│   │   ├── dos_santos_1970.pdf
│   │   ├── marini_1973.pdf
│   │   └── ... (otros clásicos)
│   │
│   ├── structural_dependency/
│   │   ├── Lopez_SDI_methodology.pdf
│   │   ├── Lopez_2025_structural_dependency.pdf
│   │   ├── SMC_theoretical_framework.pdf
│   │   ├── CH_currency_hierarchy.pdf
│   │   ├── ESR_structural_reproduction.pdf
│   │   └── SRO_social_outcomes.pdf
│   │
│   ├── world_systems_theory/
│   │   ├── wallerstein_world_systems.pdf
│   │   └── arrighi_long_twentieth_century.pdf
│   │
│   └── contemporary_dependency/
│       ├── harvey_new_imperialism.pdf
│       ├── smith_imperialism_21st_century.pdf
│       └── ... (autores recientes)
│
├── results_cache/           ← Auto-generado por backend (NO crear)
│   ├── sdi_rankings/
│   ├── smc_scores/
│   └── trajectories/
│
└── country_profiles/        ← Opcional (para más adelante)
    ├── argentina/
    ├── brazil/
    └── ...
```

---

## 📖 PDFS REQUERIDOS - TEORÍA CLÁSICA

### **1. Teoría de la Dependencia - Fundadores**

#### **Andre Gunder Frank**
- ✅ `gunder_frank_1967.pdf` - "Capitalism and Underdevelopment in Latin America" (1967)
- ✅ `gunder_frank_1969.pdf` - "Latin America: Underdevelopment or Revolution" (1969)

#### **Fernando Henrique Cardoso & Enzo Faletto**
- ✅ `cardoso_faletto_1979.pdf` - "Dependency and Development in Latin America" (1979)
  - Original: "Dependencia y desarrollo en América Latina" (1969)

#### **Samir Amin**
- ✅ `amin_1974.pdf` - "Accumulation on a World Scale" (1974)
- ✅ `amin_1976.pdf` - "Unequal Development" (1976)

#### **Theotonio dos Santos**
- ✅ `dos_santos_1970.pdf` - "The Structure of Dependence" (1970)
  - American Economic Review

#### **Ruy Mauro Marini**
- ✅ `marini_1973.pdf` - "Dialéctica de la dependencia" (1973)
- ✅ `marini_1991.pdf` - "Subdesarrollo y revolución" (1991)

---

## 📖 PDFS REQUERIDOS - STRUCTURAL DEPENDENCY (López)

### **2. Metodología SDI v2.0**

#### **Papers de López (necesarios)**
- ✅ `Lopez_SDI_methodology.pdf` - Metodología completa SDI v2.0
- ✅ `Lopez_2025_structural_dependency.pdf` - Paper principal 2025
- ✅ `Lopez_CH_index.pdf` - Currency Hierarchy Index (CH)
- ✅ `Lopez_ESR_index.pdf` - Economic & Social Reproduction (ESR)
- ✅ `Lopez_SMC_index.pdf` - State Monetary Capacity (SMC)
- ✅ `Lopez_SRO_framework.pdf` - Social Reproduction Outcomes (SRO)

**Nota:** Si tienes un documento único que cubre todo, nombrarlo `Lopez_SDI_v2.0_complete.pdf`

---

## 📖 PDFS OPCIONALES - COMPLEMENTARIOS

### **3. World-Systems Theory**

#### **Immanuel Wallerstein**
- ⚠️ `wallerstein_1974.pdf` - "The Modern World-System I" (1974)
- ⚠️ `wallerstein_2004.pdf` - "World-Systems Analysis: An Introduction" (2004)

#### **Giovanni Arrighi**
- ⚠️ `arrighi_1994.pdf` - "The Long Twentieth Century" (1994)

---

### **4. Dependency Theory - Contemporary**

#### **David Harvey**
- ⚠️ `harvey_2003.pdf` - "The New Imperialism" (2003)

#### **John Smith**
- ⚠️ `smith_2016.pdf` - "Imperialism in the Twenty-First Century" (2016)

#### **Patrick Bond**
- ⚠️ `bond_2006.pdf` - "Looting Africa: The Economics of Exploitation" (2006)

---

### **5. GVC & Trade Analysis**

#### **UNCTAD Reports**
- ⚠️ `unctad_gvc_2013.pdf` - "Global Value Chains and Development" (2013)

#### **OECD-WTO**
- ⚠️ `oecd_tiva_2015.pdf` - "Trade in Value Added" (2015)

---

## 🎯 PRIORIDAD DE DOCUMENTOS

### **ALTA PRIORIDAD (Esenciales)**
1. ✅ Gunder Frank 1967
2. ✅ Cardoso-Faletto 1979
3. ✅ Dos Santos 1970
4. ✅ Marini 1973
5. ✅ **TODOS los papers de López (SDI v2.0)**

**Sin estos, el RAG no funcionará correctamente.**

### **MEDIA PRIORIDAD (Recomendados)**
6. ⚠️ Amin 1974/1976
7. ⚠️ Wallerstein 1974/2004
8. ⚠️ Arrighi 1994

**Mejoran calidad de reportes, pero no críticos.**

### **BAJA PRIORIDAD (Opcionales)**
9. ⚠️ Harvey, Smith, Bond (contemporáneos)
10. ⚠️ UNCTAD, OECD reports

**Útiles para contexto, pueden agregarse después.**

---

## 📝 FORMATO DE ARCHIVOS

### **Naming Convention**
- Autor en minúsculas: `gunder_frank_` (no `Gunder_Frank_` o `GunderFrank_`)
- Año: `_1967` (siempre 4 dígitos)
- Extensión: `.pdf` (lowercase)

**Ejemplos correctos:**
- ✅ `cardoso_faletto_1979.pdf`
- ✅ `Lopez_SDI_methodology.pdf`
- ✅ `dos_santos_1970.pdf`

**Ejemplos incorrectos:**
- ❌ `Cardoso-Faletto-1979.PDF`
- ❌ `Lopez SDI Methodology.pdf`
- ❌ `DosSantos_70.pdf`

---

## 🔍 DÓNDE ENCONTRAR LOS PDFS

### **Teoría Clásica**
1. **JSTOR** - https://www.jstor.org/
   - Dos Santos 1970 ("The Structure of Dependence" - AER)
2. **Google Scholar** - https://scholar.google.com/
   - Buscar por título exacto
3. **Library Genesis** - https://libgen.is/
   - Libros completos (Cardoso-Faletto, Gunder Frank)
4. **Sci-Hub** - https://sci-hub.se/
   - Papers académicos

### **Papers de López**
- ✅ **Ya los tienes** (confirmaste que sí)
- Si están en Word/LaTeX, convertir a PDF primero
- Guardar versión final publicada

---

## 🛠️ PREPARACIÓN ANTES DE SESIÓN 3

### **Paso 1: Crear estructura de carpetas**
```bash
cd /Users/emiliano/Desktop/Dependency_Lab_3.0
mkdir -p data/rag/theoretical/dependency_theory_core
mkdir -p data/rag/theoretical/structural_dependency
mkdir -p data/rag/theoretical/world_systems_theory
mkdir -p data/rag/theoretical/contemporary_dependency
mkdir -p data/rag/country_profiles
```

### **Paso 2: Recopilar PDFs esenciales**
- [ ] Gunder Frank 1967
- [ ] Cardoso-Faletto 1979
- [ ] Dos Santos 1970
- [ ] Marini 1973
- [ ] Amin 1974
- [ ] **Todos los papers de López**

### **Paso 3: Renombrar y organizar**
- Aplicar naming convention
- Colocar en carpetas correspondientes
- Verificar que PDFs sean legibles (no escaneados de mala calidad)

### **Paso 4: Checklist final**
```bash
# Verificar estructura
ls -R data/rag/theoretical/

# Debe mostrar:
# dependency_theory_core/: gunder_frank_1967.pdf, cardoso_faletto_1979.pdf, ...
# structural_dependency/: Lopez_SDI_methodology.pdf, ...
```

---

## 🧪 TESTING DE CALIDAD DE PDFs

### **Criterios de calidad**
1. ✅ **OCR completo** - Texto seleccionable (no imagen escaneada)
2. ✅ **Resolución legible** - Mínimo 150 DPI
3. ✅ **Sin páginas faltantes** - Verificar índice
4. ✅ **Sin watermarks molestos** - No "DRAFT" o "PREVIEW" en cada página
5. ✅ **Idioma correcto** - Inglés o español según corresponda

### **Cómo verificar OCR**
1. Abrir PDF
2. Intentar seleccionar texto con cursor
3. Si se puede copiar/pegar → ✅ OCR OK
4. Si no se puede seleccionar → ❌ Imagen escaneada (buscar otra versión)

---

## 📊 METADATA PARA TRACKING

### **metadata.json** (crear en `/data/rag/theoretical/`)

```json
{
  "indexed_date": "2026-03-27",
  "total_documents": 12,
  "categories": {
    "dependency_theory_core": 5,
    "structural_dependency": 6,
    "world_systems_theory": 2,
    "contemporary_dependency": 3
  },
  "documents": [
    {
      "filename": "gunder_frank_1967.pdf",
      "title": "Capitalism and Underdevelopment in Latin America",
      "author": "Andre Gunder Frank",
      "year": 1967,
      "category": "dependency_theory_core",
      "language": "en",
      "pages": 298,
      "ocr_quality": "excellent"
    },
    {
      "filename": "cardoso_faletto_1979.pdf",
      "title": "Dependency and Development in Latin America",
      "author": "Fernando Henrique Cardoso & Enzo Faletto",
      "year": 1979,
      "category": "dependency_theory_core",
      "language": "en",
      "pages": 227,
      "ocr_quality": "excellent"
    },
    {
      "filename": "Lopez_SDI_methodology.pdf",
      "title": "Structural Dependency Index v2.0 - Methodological Framework",
      "author": "López",
      "year": 2025,
      "category": "structural_dependency",
      "language": "en/es",
      "pages": null,
      "ocr_quality": "native_digital"
    }
    // ... agregar todos los documentos
  ]
}
```

**Nota:** Este metadata.json es opcional pero muy útil para tracking.

---

## 🚀 CUANDO ESTÉ LISTO

### **Checklist Final**
- [ ] Estructura de carpetas creada
- [ ] Mínimo 5 PDFs esenciales colocados
- [ ] Todos los papers de López en `/structural_dependency/`
- [ ] PDFs con OCR verificado
- [ ] metadata.json creado (opcional)

### **Notificar que estás listo con:**
"Listo para Sesión 3 - Theoretical RAG. Tengo X documentos en `/data/rag/theoretical/`"

---

## 💡 TIPS

### **Tip 1: Versiones en español**
- Si paper está en español (Marini, por ejemplo), está OK
- Backend RAG procesará ambos idiomas
- Claude maneja español e inglés perfectamente

### **Tip 2: Versiones editadas**
- Si tienes versión editada de López (con tus notas), crear copia limpia
- RAG indexará la versión sin anotaciones

### **Tip 3: Multi-paper documents**
- Si un PDF contiene varios papers (compilación), está OK
- Backend chunkeará automáticamente

### **Tip 4: Tamaño de archivos**
- PDFs grandes (>50MB) pueden tardar en indexar
- Considerar comprimir si es necesario (manteniendo calidad OCR)

---

## ❓ FAQ

**P: ¿Qué pasa si no tengo un PDF?**
R: RAG seguirá funcionando con los que tengas. Más PDFs = mejor calidad de reportes.

**P: ¿Puedo agregar PDFs después?**
R: Sí, re-ejecutar indexación agregará nuevos documentos.

**P: ¿Formatos alternativos (DOCX, TXT)?**
R: Backend puede adaptarse, pero PDF es preferido (preserva formato, citas, etc.)

**P: ¿Libros completos o solo capítulos?**
R: Libros completos OK. Backend chunkeará en secciones relevantes.

**P: ¿Papers en otros idiomas (francés, alemán)?**
R: Claude maneja múltiples idiomas, pero inglés/español son óptimos para este proyecto.

---

**Preparación estimada:** 1-2 horas (buscar, descargar, renombrar, organizar)

**Esto es para DESPUÉS de Session Tracker (Sesión 1-2)**, no para mañana.

---

**¿Preguntas sobre la preparación de PDFs?**
