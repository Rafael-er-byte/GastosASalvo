# Guía Rápida de Configuración - GastosASalvo

## 📋 Requisitos
- Visual Studio 2022 o superior con la carga de trabajo **"Desarrollo de escritorio de .NET"**
- Git

---

## 🔽 1. Clonar el Repositorio

### En Visual Studio:
1. Abre Visual Studio
2. Selecciona **"Clonar un repositorio"**
3. Pega la URL:
```
https://github.com/Rafael-er-byte/GastosASalvo
```
4. Elige la ubicación y haz clic en **"Clonar"**

### En Terminal (PowerShell/CMD):
```powershell
cd C:\Users\TuUsuario\source\repos\
git clone https://github.com/Rafael-er-byte/GastosASalvo.git
cd GastosASalvo
```

---

## 📂 2. Abrir el Proyecto

1. Abre Visual Studio
2. **Archivo > Abrir > Proyecto/Solución**
3. Selecciona el archivo **`GastosASalvo.sln`**

---

## 🔀 3. Trabajar con Ramas

### Ver y Cambiar de Rama:
- **Método 1**: Haz clic en el nombre de la rama en la **barra de estado** (esquina inferior derecha)
- **Método 2**: **Ver > Cambios de Git** → desplegable de ramas en la parte superior

### Obtener Cambios (Fetch/Pull):
1. **Ver > Cambios de Git** (`Ctrl+0, Ctrl+G`)
2. Haz clic en **"Capturar"** para ver cambios disponibles
3. Haz clic en **"Incorporar"** (↓) para descargarlos

### Crear Nueva Rama:
1. **Git > Nueva rama**
2. Nombra tu rama
3. Haz clic en **"Crear"**

---

## 🎨 4. Usar el Diseñador WinForms

1. En el **Explorador de soluciones**, doble clic en `Form1.cs`
2. Se abrirá el diseñador visual
3. Usa estas teclas:
   - `Ctrl+Alt+X` - Abrir **Cuadro de herramientas** (controles)
   - `F4` - Abrir **Propiedades**
   - `F7` - Ver código
   - `Shift+F7` - Volver al diseñador

---

## ▶️ 5. Ejecutar el Proyecto

- Presiona `F5` para ejecutar con depuración
- O presiona `Ctrl+F5` para ejecutar sin depuración

Verás la ventana de la aplicación (UI)

---

## 📁 Estructura del Proyecto

```
GastosASalvo/
├── GastosASalvo/
│   ├── Business/          ← Lógica de negocio (funciones para la UI)
│   ├── Form1.cs           ← Formulario principal
│   └── Program.cs         ← Punto de entrada
└── GastosASalvo.sln       ← Archivo de solución
```

---

## 🔄 Guardar Cambios

1. **Ver > Cambios de Git**
2. Revisa archivos modificados
3. Escribe mensaje del commit
4. **"Confirmar todo"**
5. **"Insertar"** (↑) para hacer push

---

¡Listo! Ya puedes trabajar en el proyecto.
