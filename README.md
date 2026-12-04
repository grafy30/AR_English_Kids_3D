<h1 align="center">🍎 AR English Kids 3D</h1>
<p align="center"><strong>Del papel a una palabra en inglés</strong><br>
Una experiencia de realidad aumentada para aprender vocabulario con tarjetas, modelos 3D y audio.</p>

<p align="center">
  <a href="https://github.com/grafy30/AR_English_Kids_3D/releases"><strong>📲 Versiones para Android</strong></a>
  · <a href="#probar-la-actividad">Probar la actividad</a>
  · <a href="#abrir-el-proyecto-en-unity">Abrir en Unity</a>
</p>

---

## Una letra, una imagen y una palabra

¿Qué ocurre cuando un estudiante apunta la cámara a la página de la letra **A**? La aplicación reconoce la imagen y muestra una manzana en 3D. El audio en inglés relaciona el objeto con la palabra **apple**. El docente puede pedir al estudiante que escuche, repita la palabra y nombre el objeto una vez más por su cuenta.

| 📷 Enfoca | 🍎 Observa | 🔊 Escucha y repite |
|:---:|:---:|:---:|
| La página A con la cámara | Una manzana en 3D | *Apple* |

## Probar la actividad

Necesitas un teléfono Android compatible con realidad aumentada, el instalador **APK** y la **imagen de la página A** que reconoce la aplicación.

1. Abre [Releases](https://github.com/grafy30/AR_English_Kids_3D/releases). En la versión que quieras probar, despliega **Assets** y descarga el archivo que termina en `.apk`. Busca allí también el marcador de la página A.
2. Instala el APK en el teléfono. Abre la aplicación y concede acceso a la cámara cuando lo solicite.
3. Imprime el marcador o muéstralo en una segunda pantalla. Mantén toda la página dentro del encuadre y evita los reflejos.
4. Cuando aparezca la manzana, sube el volumen multimedia para escuchar la pronunciación de *apple*.

> **Si la manzana no aparece**, usa la misma imagen de referencia que se utilizó para crear la actividad. Una tarjeta distinta con la letra A puede producir un resultado diferente.

## Abrir el proyecto en Unity

1. Clona el repositorio:
   ```bash
   git clone https://github.com/grafy30/AR_English_Kids_3D.git
   ```
2. En **Unity Hub**, agrega la carpeta clonada que contiene `Assets`, `Packages` y `ProjectSettings`. Usa la versión del editor indicada en [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
3. Deja que Unity importe los recursos. Busca la escena **AR_Main** en la ventana *Project* y ábrela.
4. Para probar el seguimiento con la cámara, instala el módulo **Android Build Support** correspondiente al editor y compila el proyecto para un teléfono compatible.

| Dónde mirar | Qué encontrarás |
|---|---|
| [Assets](Assets/) | Escenas, scripts, imágenes de referencia, modelos y audio. |
| [Apple_AR.fbx](Assets/AR_English/Models/Apple_AR.fbx) | Modelo de la manzana que se utiliza en la actividad. |
| [Packages/manifest.json](Packages/manifest.json) | Dependencias del proyecto de Unity. |
| [ProjectSettings](ProjectSettings/) | Configuración del editor y del proyecto. |

## Autor

**Wilson Walter Guzmán Arispe** · [@grafy30](https://github.com/grafy30)  
Proyecto de investigación en Ingeniería de Sistemas e Informática sobre el uso de realidad aumentada en el aprendizaje de vocabulario en inglés.
