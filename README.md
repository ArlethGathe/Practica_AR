# Práctica AR · CasaGathe

Maqueta del departamento para Android con cámara en vivo, detección de superficies horizontales y anclaje espacial. El proyecto utiliza Unity 6000.6.5f1, AR Foundation y ARCore.

## Uso en el celular

1. Abre la app en un Android compatible con ARCore y permite el acceso a la cámara.
2. Apunta a una mesa o al piso y mueve el celular lentamente para detectar la superficie.
3. Toca la superficie para colocar la maqueta. Rodea la maqueta para verla desde distintos ángulos.
4. Usa **Ver interior** para ocultar la azotea y **Volver a colocar** para empezar de nuevo.

## Abrir y compilar

1. Agrega esta carpeta en Unity Hub y abre el proyecto con Unity 6000.6.5f1.
2. Abre la escena `Assets/Scenes/Departamento.unity`. En **Play**, el Editor muestra una vista previa que se puede girar con el ratón.
3. Instala **Android Build Support**, el **SDK/NDK** y **OpenJDK** para esa versión desde Unity Hub.
4. Selecciona Android en **File → Build Profiles**. Ejecuta **CasaGathe AR → Configurar Android** para aplicar ARCore y preparar el renderizado de la cámara.
5. Usa **Build And Run** con un celular Android ARM64 compatible. Unity debe poder descargar los paquetes al importar el proyecto.

La cámara, la detección de superficies y el anclaje requieren un dispositivo compatible.
