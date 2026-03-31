# 📥 RESUMEN EJECUTIVO: Descargas Manuales SMC

**Antes de continuar con Fase 3 (SMC), necesitas descargar manualmente estos datasets.**

---

## 🎯 DECISIÓN RÁPIDA

| Variable | URL | Esfuerzo | Prioridad | ¿Descargar? |
|----------|-----|----------|-----------|-------------|
| **KAOPEN** | [Chinn-Ito](http://web.pdx.edu/~ito/Chinn-Ito_website.htm) | 15 min | 🔴 ALTA | ✅ SÍ |
| **Monetary Sov** | [Ilzetzki-RR](https://www.ilzetzki.com/irr-data) | 2-3h | 🔴 ALTA | ✅ SÍ |
| **CBI** | [Garriga](http://www.acarlogarriga.com/) | 1h | 🟡 MEDIA | ⚠️ Si hay tiempo |
| **FDI Regulation** | [OECD FDI Index](https://stats.oecd.org/Index.aspx?DataSetCode=FDIINDEX) | 30 min | 🟡 MEDIA | ⚠️ Si hay tiempo |
| **Public Emp** | [OECD.Stat](https://stats.oecd.org/) | 1h | 🟢 BAJA | ❌ EXCLUIR |

---

## 🚦 ESTRATEGIA RECOMENDADA

### OPCIÓN 1: Descarga Completa (Óptimo)
**Tiempo**: ~5 horas  
**SMC resultante**: 7/7 variables (100%)  
**Descargar**: KAOPEN + Monetary Sov + CBI + FDI Regulation + Public Emp

### OPCIÓN 2: Descarga Prioritaria (Recomendado) ⭐
**Tiempo**: ~3 horas  
**SMC resultante**: 5/7 variables (71%)  
**Descargar**: KAOPEN + Monetary Sov + CBI + FDI Regulation  
**Excluir**: Public Emp (baja cobertura)

### OPCIÓN 3: Descarga Mínima (Funcional)
**Tiempo**: ~2-3 horas  
**SMC resultante**: 4/7 variables (57%)  
**Descargar**: KAOPEN + Monetary Sov  
**Excluir**: CBI, FDI Regulation, Public Emp  
**Ya tenemos**: mva, gfcf_public (World Bank)

---

## 📊 VARIABLES YA DISPONIBLES (No requieren descarga)

✅ **mva** - Manufacturing Value Added (World Bank)  
✅ **gfcf_public** - Public Investment proxy (World Bank)

**Total disponible**: 2/7 (29%)

---

## 🔍 DETALLE POR VARIABLE

### 1. KAOPEN (Capital Account Openness) 🔴
- **Descarga**: Excel → CSV
- **Complejidad**: Baja (directa)
- **Cobertura**: 180 países, 1970-2022
- **Procesamiento**: Normalizar + Invertir
- **Crítico porque**: Mide control de flujos de capital

### 2. Monetary Sovereignty (Ilzetzki-RR) 🔴
- **Descarga**: Excel → CSV
- **Complejidad**: Alta (requiere codificación manual)
- **Cobertura**: 180 países, 1946-2019
- **Procesamiento**: Codificar régimen cambiario → [0,1]
- **Crítico porque**: Mide autonomía política monetaria

### 3. CBI (Central Bank Independence) 🟡
- **Descarga**: Stata (.dta) → CSV
- **Complejidad**: Media (conversión + limpieza)
- **Cobertura**: 180 países, 1970-2017
- **Procesamiento**: Normalizar + Invertir
- **Importante porque**: Mide autonomía banco central

### 4. FDI Regulation (OECD) 🟡
- **Descarga**: OECD.Stat → CSV
- **Complejidad**: Baja (directa)
- **Cobertura**: ~25/42 países, 1997-2022 (irregular)
- **Procesamiento**: Normalizar (ya orientado correctamente)
- **Importante porque**: Mide restricciones a FDI

### 5. Public Employment 🟢
- **Descarga**: OECD.Stat → CSV
- **Complejidad**: Media (definiciones varían)
- **Cobertura**: ~15-20/42 países OECD
- **Procesamiento**: Normalizar
- **Opcional porque**: Baja cobertura, no crítico

---

## ⚙️ SIGUIENTE PASO DESPUÉS DE DESCARGAR

Una vez descargados los datasets, ejecutaré automáticamente:

1. Scripts de limpieza por variable
2. Filtrado a 42 países + período 1996-2023
3. Normalización [0,1]
4. Inversión donde corresponda
5. Generación de `SMC.csv` base integrada
6. Análisis estadístico completo

**No necesitas hacer nada manual excepto la descarga inicial.**

---

## ❓ ¿QUÉ OPCIÓN ELEGIR?

**Elige OPCIÓN 2 (Prioritaria)** si:
- ✅ Tienes ~3 horas disponibles
- ✅ Quieres SMC robusto (5/7 variables)
- ✅ Quieres balance entre esfuerzo y calidad

**Elige OPCIÓN 3 (Mínima)** si:
- ✅ Tienes poco tiempo (~2h)
- ✅ Aceptas SMC funcional pero limitado (4/7 variables)
- ✅ Quieres avanzar rápido a SDI v2.0

**Elige OPCIÓN 1 (Completa)** si:
- ✅ Tienes tiempo (~5h)
- ✅ Quieres SMC comprehensivo
- ✅ Publicarás/usarás resultados académicamente

---

## 📋 CHECKLIST RÁPIDO

```
☐ Decidir estrategia (Opción 1, 2, o 3)
☐ Descargar KAOPEN → data/input/SMC/kaopen_raw.csv
☐ Descargar Monetary Sov → data/input/SMC/monetary_sov_raw.csv
☐ [Opcional] Descargar CBI → data/input/SMC/cbi_raw.csv
☐ [Opcional] Descargar FDI Reg → data/input/SMC/fdi_regulation_raw.csv
☐ [Opcional] Descargar Public Emp → data/input/SMC/public_emp_raw.csv
☐ Avisar cuando esté listo → Continuar automáticamente con Fase 3
```

---

**Detalle completo en**: `BASES_MANUALES_REQUERIDAS.md`
