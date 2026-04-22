# Frontend React - Catálogo de Productos

Frontend inicial en React + Vite para la prueba técnica.

## Funcionalidad actual
- Pantalla de login
- Consumo de `POST /api/auth/login`
- Guardado del token JWT en `localStorage`
- Mensajes simples de éxito/error

## Requisitos
- Node.js 18+ recomendado

## Configuración
1. Copia el archivo de ejemplo:

```powershell
Copy-Item .env.example .env
```

2. Ajusta la URL de la API si es necesario:

```env
VITE_API_BASE_URL=https://localhost:7024
```

3. Instala dependencias:

```powershell
npm install
```

4. Ejecuta el frontend:

```powershell
npm run dev
```

## Usuario de prueba
- Email: `admin@test.com`
- Password: `Test123`
