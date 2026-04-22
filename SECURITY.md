# 🔐 Configuración de Seguridad - IMPORTANTE

## ⚠️ Archivos que NO deben subirse al repositorio

### 🚫 `.gitignore` configurado para ignorar:

1. **`appsettings.Development.json`**
   - Contiene configuraciones locales
   - Puede incluir connection strings con credenciales
   - JWT keys específicas de desarrollo

2. **`launchSettings.json`**
   - Configuración específica de Visual Studio
   - Varía por desarrollador

3. **`.env` y variantes**
   - Variables de entorno
   - Secretos de aplicación

4. **Archivos de base de datos local**
   - `*.db`, `*.sqlite`
   - Bases de datos SQLite locales

## ✅ Archivos que SÍ deben estar en el repositorio

1. **`appsettings.json`**
   - Configuración base compartida
   - ⚠️ **NO incluir secretos aquí**
   - Usar valores por defecto o placeholders

2. **`appsettings.Development.json.example`**
   - Plantilla para otros desarrolladores
   - Incluye estructura pero no valores sensibles

## 🔑 Configuración de JWT Key

### ❌ NUNCA hacer esto:
```json
{
  "JwtSettings": {
    "Key": "clave123"  // ❌ Inseguro y hardcoded
  }
}
```

### ✅ SIEMPRE hacer esto:

**En `appsettings.json` (repositorio):**
```json
{
  "JwtSettings": {
    "Key": "PLACEHOLDER_KEY_MUST_BE_CONFIGURED",
    "Issuer": "CatalogoApi",
    "Audience": "CatalogoApiUsers"
  }
}
```

**En `appsettings.Development.json` (NO en repositorio):**
```json
{
  "JwtSettings": {
    "Key": "TuClaveSeguraDeAlMenos32CaracteresUnica!@#2024",
    "Issuer": "CatalogoApi",
    "Audience": "CatalogoApiUsers"
  }
}
```

## 🛠️ Pasos para un nuevo desarrollador

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com/jusermer/CatalogoProductos.git
   cd CatalogoProductos
   ```

2. **Copiar archivo de configuración:**
   ```bash
   # Windows
   Copy-Item Api\appsettings.Development.json.example Api\appsettings.Development.json

   # Linux/Mac
   cp Api/appsettings.Development.json.example Api/appsettings.Development.json
   ```

3. **Editar configuración local:**
   - Abrir `Api/appsettings.Development.json`
   - Cambiar `JwtSettings.Key` por una clave segura
   - Ajustar `ConnectionStrings` si es necesario

4. **Ejecutar aplicación:**
   ```bash
   dotnet run --project Api
   ```

## 🔒 Generación de JWT Key segura

### PowerShell:
```powershell
-join ((48..57) + (65..90) + (97..122) | Get-Random -Count 32 | ForEach-Object {[char]$_})
```

### C# en Visual Studio:
```csharp
using System.Security.Cryptography;
var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
Console.WriteLine(key);
```

### Online (usar con precaución):
- https://randomkeygen.com/
- https://www.random.org/strings/

## 📋 Checklist antes de commit

Antes de hacer `git add` o `git commit`, verifica:

- [ ] No hay archivos `appsettings.Development.json` en staging
- [ ] No hay archivos `launchSettings.json` en staging
- [ ] No hay archivos `.env` en staging
- [ ] `appsettings.json` no contiene secretos
- [ ] JWT Key en `appsettings.json` es un placeholder

### Verificar con:
```bash
git status
git diff --cached
```

## 🚨 ¿Qué hacer si subiste un secreto por error?

1. **Remover del tracking (mantener archivo local):**
   ```bash
   git rm --cached Api/appsettings.Development.json
   git commit -m "Remove sensitive configuration file"
   git push
   ```

2. **Cambiar INMEDIATAMENTE:**
   - JWT Keys expuestas
   - Contraseñas de base de datos
   - API Keys
   - Cualquier otro secreto

3. **Considerar:**
   - Rotar credenciales
   - Revisar logs de acceso
   - Notificar al equipo

## 📚 Recursos adicionales

- [ASP.NET Core User Secrets](https://docs.microsoft.com/en-us/aspnet/core/security/app-secrets)
- [Azure Key Vault](https://azure.microsoft.com/en-us/services/key-vault/)
- [Git Best Practices for Secrets](https://github.com/git-guides/git-rm)

---

**Recuerda:** La seguridad de la aplicación comienza con proteger los secretos desde el desarrollo local. 🔒
