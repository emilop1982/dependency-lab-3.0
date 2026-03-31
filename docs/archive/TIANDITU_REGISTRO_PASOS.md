# REGISTRO TIANDITU - PASOS EXACTOS

## 📋 PASO A PASO

### 1️⃣ REGISTRO (Página que se acaba de abrir)

**URL:** https://console.tianditu.gov.cn/api/register

**Campos del formulario:**
```
用户名 (Username):     [tu_nombre_usuario]
电子邮箱 (Email):       [tu_email@example.com]
密码 (Password):        [tu_contraseña]
确认密码 (Confirm):     [misma_contraseña]
验证码 (Captcha):       [código_de_imagen]
```

**Botón:** 立即注册 (Registrarse ahora)

---

### 2️⃣ VERIFICAR EMAIL

1. Revisa tu email
2. Busca mensaje de: 天地图 (Tianditu)
3. Click en link de verificación

---

### 3️⃣ INICIAR SESIÓN

**URL:** https://console.tianditu.gov.cn/api/login

Ingresa con:
- Email
- Contraseña

---

### 4️⃣ CREAR APLICACIÓN (CLAVE)

**URL después de login:** https://console.tianditu.gov.cn/api/key

**Click en:** 创建新应用 (Crear nueva aplicación)

**Formulario:**
```
应用名称 (Nombre):      Dependency Lab Dashboard
应用类型 (Tipo):        浏览器端 (Browser) ← IMPORTANTE
服务类型:               ✓ 地图API (Map API)
域名 (Dominio):         localhost
                       (o tu dominio si lo tienes)
```

**Botón:** 提交 (Submit)

---

### 5️⃣ COPIAR TOKEN

Después de crear, verás una tabla con:
```
应用名称: Dependency Lab Dashboard
Key (密钥): [TOKEN_DE_40_CARACTERES]
```

**Copiar el Key (密钥)** - Este es tu token!

Ejemplo: `a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6q7r8s9t0`

---

## 🔧 CONFIGURAR TOKEN EN DASHBOARD

### Método 1: Manual

1. Abrir: `frontend/public/dashboard-with-ai-reports.html`
2. Buscar línea ~4613:
   ```javascript
   const TIANDITU_TOKEN = 'YOUR_TIANDITU_TOKEN_HERE';
   ```
3. Reemplazar con:
   ```javascript
   const TIANDITU_TOKEN = 'tu_token_de_40_caracteres';
   ```
4. Guardar archivo

### Método 2: Yo lo hago por ti

Una vez que tengas el token, dímelo y yo lo configuro automáticamente.

---

## ✅ VERIFICAR

1. Recargar dashboard en navegador (F5)
2. Tab "SDI Overview" → Generate SDI Map
3. Deberías ver:
   - Mapa con nombres en chino/inglés
   - Línea de 10 segmentos en Mar del Sur de China
   - Taiwan representado correctamente

---

## ⏱️ TIEMPO ESTIMADO

- Registro: 2 min
- Verificar email: 1 min
- Login + crear app: 2 min
- **TOTAL: ~5 minutos**

---

## 🆘 SI HAY PROBLEMAS

### Error: "Email already registered"
→ Usa otro email o recupera contraseña

### No llega email de verificación
→ Revisa spam/correo no deseado
→ Espera 5 minutos
→ Reenviar verificación

### No puedo leer chino
→ Usa Google Translate en navegador
→ Chrome: Click derecho → "Translate to English"
→ O sigue los pasos exactos de arriba

---

**¿Listo? Dame el token cuando lo tengas y lo configuro!**
