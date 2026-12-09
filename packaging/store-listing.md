# Microsoft Store listing (version 1.1.0)

Paste each block into Partner Center → your app → Store listings → the matching language. Screenshots for each language are in `packaging/store/<language code>/` (for example `packaging/store/uk/`), four per language, in the order of the captions below. The live Store version is 1.0.0, so the release notes below list everything new since then.

## Same for every language

**Product name**

```text
Unity Project CleanUp
```

**Developed by**

```text
TheDeiw
```

**Copyright and trademark info**

```text
© 2026 TheDeiw. Unity is a trademark of Unity Technologies; this app is not affiliated with Unity Technologies.
```

**Super hero art (16:9, 1920×1080):** `packaging/store/superhero-1920x1080.png` (dark and light theme side by side, no text)

## Properties and submission options

- Category: Developer tools
- Price: Free
- Privacy policy URL: https://thedeiw.github.io/Unity-project-CleanUp/privacy.html
- Website: https://thedeiw.github.io/Unity-project-CleanUp/
- Support: https://github.com/TheDeiw/Unity-project-CleanUp/issues
- Minimum OS: Windows 10 version 1809, x64

**Why runFullTrust is needed**

```text
This is a packaged WPF desktop app. It needs full trust to scan folders the user selects and to delete Unity cache folders and downloaded Asset Store packages in the user profile, only after the user confirms.
```

**Notes for certification**

```text
No account is needed. Unity does not have to be installed. To test: create a folder "Demo" containing an empty "Assets" folder, a file "ProjectSettings\ProjectVersion.txt" with the line "m_EditorVersion: 6000.3.25f1", and any file inside "Library\Bee". In the app, choose the parent folder of "Demo", press Analyze, then use Light clean or Full clean. Only Library, Temp, obj and Logs are deleted, after confirmation. The "Global caches" page (left menu) lists Unity shared caches if present; nothing is deleted without confirmation. The app makes no network connections.
```


---

## English (United States) — en-us

**Short description**

```text
Free up gigabytes of disk space taken by Unity caches. Find every project in a folder, see how much of it is cache, and clean projects and Unity global caches.
```

**Description**

```text
Unity quietly eats your disk. Every project keeps caches that Unity can rebuild, and Unity also stores shared downloads in your user profile. Unity Project CleanUp shows how much space they take and removes what you choose.

Choose a folder and press Analyze. The app finds every Unity project inside it, including subfolders.

• Light clean deletes the build cache (Library\Bee): compiled scripts and build artifacts. The next build takes longer.
• Full clean deletes Library, Temp, obj and Logs. It frees the most; Unity reimports the project the next time you open it, and the active build platform and last open scene reset.

• Finds Unity projects in a folder, including subfolders
• Shows each project size and how much of it is cache
• Cleans one project or several at once
• Global caches page: Asset Store downloads, package cache and lighting (GI) cache
• Delete downloaded Asset Store packages one by one
• Opens any project or cache folder in File Explorer
• Asks for confirmation before every delete
• Never touches Assets, Packages or ProjectSettings; skips projects open in Unity
• Light and dark themes, or follow Windows
• Available in 11 languages, follows your Windows language

No accounts, no ads, no tracking, no network connections. Free and open source (MIT license).

Unity Project CleanUp is an independent tool and is not affiliated with or endorsed by Unity Technologies. Unity is a trademark of Unity Technologies.
```

**What's new in this version**

```text
New: Global caches page with individual Asset Store packages, light theme, 11 languages that switch without restarting, Open folder buttons and smooth scrolling. Safety fix: linked (junction) folders are no longer followed when deleting.
```

**Product features** (one per field)

```text
Finds Unity projects in a folder, including subfolders
Shows each project size and how much of it is cache
Cleans one project or several at once
Global caches page: Asset Store downloads, package cache and lighting (GI) cache
Delete downloaded Asset Store packages one by one
Opens any project or cache folder in File Explorer
Asks for confirmation before every delete
Never touches Assets, Packages or ProjectSettings; skips projects open in Unity
Light and dark themes, or follow Windows
Available in 11 languages, follows your Windows language
```

**Search terms** (one per field)

```text
unity cache
disk cleanup
free disk space
game development
library folder
asset store cache
cache cleaner
```

**Screenshot captions**

```text
en-us/01-projects.png: See how much of each Unity project is cache.
en-us/02-confirm.png: Every delete asks for confirmation first.
en-us/03-global-caches.png: Clean Unity global caches and single Asset Store packages.
en-us/04-light-theme.png: Light or dark theme, in 11 languages.
```


---

## Українська — uk

**Short description**

```text
Звільніть гігабайти місця, зайняті кешем Unity. Знайдіть усі проєкти в папці, побачте, скільки в них кешу, й очистьте проєкти та глобальні кеші Unity.
```

**Description**

```text
Unity непомітно забирає місце на диску. Кожен проєкт зберігає кеш, який Unity може відновити, а спільні завантаження лежать у вашому профілі. Unity Project CleanUp показує, скільки вони займають, і видаляє те, що ви виберете.

Виберіть папку та натисніть «Аналізувати». Програма знайде всі Unity-проєкти в ній, зокрема в підпапках.

• Легке очищення видаляє кеш збірки (Library\Bee): скомпільовані скрипти й артефакти. Наступна збірка триватиме довше.
• Повне очищення видаляє Library, Temp, obj і Logs. Воно звільняє найбільше; під час наступного відкриття Unity реімпортує проєкт, а активна платформа та остання сцена скинуться.

• Знаходить Unity-проєкти в папці та підпапках
• Показує розмір кожного проєкту й частку кешу
• Очищає один проєкт або кілька одразу
• Сторінка глобальних кешів: Asset Store, пакети та освітлення (GI)
• Видалення завантажених пакетів Asset Store по одному
• Відкриває папку проєкту чи кешу у Провіднику
• Просить підтвердження перед кожним видаленням
• Не чіпає Assets, Packages і ProjectSettings; пропускає відкриті в Unity проєкти
• Світла й темна теми або як у Windows
• 11 мов, мова визначається за налаштуваннями Windows

Без облікових записів, реклами, стеження та мережевих з’єднань. Безкоштовно, з відкритим кодом (ліцензія MIT).

Unity Project CleanUp — незалежний інструмент, не пов’язаний з Unity Technologies і не схвалений нею. Unity є торговою маркою Unity Technologies.
```

**What's new in this version**

```text
Нове: сторінка глобальних кешів з окремими пакетами Asset Store, світла тема, 11 мов, які перемикаються без перезапуску, кнопки «Відкрити папку» та плавна прокрутка. Виправлення безпеки: під час видалення програма більше не переходить за посиланнями (junction).
```

**Product features** (one per field)

```text
Знаходить Unity-проєкти в папці та підпапках
Показує розмір кожного проєкту й частку кешу
Очищає один проєкт або кілька одразу
Сторінка глобальних кешів: Asset Store, пакети та освітлення (GI)
Видалення завантажених пакетів Asset Store по одному
Відкриває папку проєкту чи кешу у Провіднику
Просить підтвердження перед кожним видаленням
Не чіпає Assets, Packages і ProjectSettings; пропускає відкриті в Unity проєкти
Світла й темна теми або як у Windows
11 мов, мова визначається за налаштуваннями Windows
```

**Search terms** (one per field)

```text
кеш unity
очищення диска
звільнити місце
розробка ігор
папка library
unity cache
asset store
```

**Screenshot captions**

```text
uk/01-projects.png: Побачте, скільки в кожному Unity-проєкті кешу.
uk/02-confirm.png: Перед кожним видаленням — підтвердження.
uk/03-global-caches.png: Очищайте глобальні кеші Unity та окремі пакети Asset Store.
uk/04-light-theme.png: Світла чи темна тема, 11 мов.
```


---

## 简体中文 — zh-Hans

**Short description**

```text
释放被 Unity 缓存占用的数 GB 磁盘空间。查找文件夹中的所有项目，查看缓存大小，并清理项目和 Unity 全局缓存。
```

**Description**

```text
Unity 会悄悄占用磁盘。每个项目都保存着可重新生成的缓存，Unity 还在用户目录中保存共享下载内容。Unity Project CleanUp 显示它们占用的空间，并删除您选择的内容。

选择文件夹并点击“分析”，应用会找出其中（包括子文件夹）的所有 Unity 项目。

• 轻度清理删除构建缓存 (Library\Bee)：已编译脚本和构建产物。下次构建时间会更长。
• 完全清理删除 Library、Temp、obj 和 Logs，释放空间最多；下次打开时 Unity 会重新导入项目，当前构建平台和上次打开的场景会重置。

• 查找文件夹及子文件夹中的 Unity 项目
• 显示每个项目的大小和缓存占比
• 一次清理一个或多个项目
• 全局缓存页面：Asset Store 下载、包缓存和光照 (GI) 缓存
• 逐个删除已下载的 Asset Store 资源包
• 在文件资源管理器中打开项目或缓存文件夹
• 每次删除前都要求确认
• 绝不改动 Assets、Packages、ProjectSettings；跳过在 Unity 中打开的项目
• 浅色和深色主题，或跟随 Windows
• 支持 11 种语言，自动跟随 Windows 语言

无账户、无广告、无跟踪、不联网。免费开源（MIT 许可证）。

Unity Project CleanUp 是独立工具，与 Unity Technologies 无关联，也未获其认可。Unity 是 Unity Technologies 的商标。
```

**What's new in this version**

```text
新功能：全局缓存页面（可单独删除 Asset Store 包）、浅色主题、11 种语言且切换无需重启、“打开文件夹”按钮和平滑滚动。安全修复：删除时不再跟随链接（联接）文件夹。
```

**Product features** (one per field)

```text
查找文件夹及子文件夹中的 Unity 项目
显示每个项目的大小和缓存占比
一次清理一个或多个项目
全局缓存页面：Asset Store 下载、包缓存和光照 (GI) 缓存
逐个删除已下载的 Asset Store 资源包
在文件资源管理器中打开项目或缓存文件夹
每次删除前都要求确认
绝不改动 Assets、Packages、ProjectSettings；跳过在 Unity 中打开的项目
浅色和深色主题，或跟随 Windows
支持 11 种语言，自动跟随 Windows 语言
```

**Search terms** (one per field)

```text
unity 缓存
磁盘清理
释放空间
游戏开发
library 文件夹
asset store
缓存清理
```

**Screenshot captions**

```text
zh-Hans/01-projects.png: 查看每个 Unity 项目中缓存占多少。
zh-Hans/02-confirm.png: 每次删除前都会先确认。
zh-Hans/03-global-caches.png: 清理 Unity 全局缓存和单个 Asset Store 资源包。
zh-Hans/04-light-theme.png: 浅色或深色主题，支持 11 种语言。
```


---

## हिन्दी — hi

**Short description**

```text
Unity कैश से घिरी कई GB डिस्क जगह खाली करें। फ़ोल्डर के सभी प्रोजेक्ट खोजें, कैश का आकार देखें और प्रोजेक्ट व Unity के ग्लोबल कैश साफ़ करें।
```

**Description**

```text
Unity चुपचाप डिस्क भरता है। हर प्रोजेक्ट में ऐसा कैश होता है जिसे Unity दोबारा बना सकता है, और साझा डाउनलोड आपकी यूज़र प्रोफ़ाइल में रहते हैं। Unity Project CleanUp उनका आकार दिखाता है और आपकी चुनी चीज़ें हटाता है।

फ़ोल्डर चुनें और “विश्लेषण करें” दबाएँ। ऐप सबफ़ोल्डर सहित सभी Unity प्रोजेक्ट खोज लेता है।

• हल्की सफ़ाई बिल्ड कैश (Library\Bee) हटाती है: कंपाइल स्क्रिप्ट और बिल्ड फ़ाइलें। अगला बिल्ड ज़्यादा समय लेगा।
• पूरी सफ़ाई Library, Temp, obj और Logs हटाती है। सबसे ज़्यादा जगह खाली होती है; अगली बार Unity प्रोजेक्ट दोबारा इम्पोर्ट करता है और सक्रिय बिल्ड प्लेटफ़ॉर्म व आख़िरी सीन रीसेट होते हैं।

• फ़ोल्डर और सबफ़ोल्डर में Unity प्रोजेक्ट खोजता है
• हर प्रोजेक्ट का आकार और कैश का हिस्सा दिखाता है
• एक या कई प्रोजेक्ट एक साथ साफ़ करें
• ग्लोबल कैश पेज: Asset Store डाउनलोड, पैकेज कैश और लाइटिंग (GI) कैश
• डाउनलोड किए Asset Store पैकेज एक-एक कर हटाएँ
• प्रोजेक्ट या कैश फ़ोल्डर File Explorer में खोलें
• हर हटाने से पहले पुष्टि माँगता है
• Assets, Packages, ProjectSettings को कभी नहीं छूता; Unity में खुले प्रोजेक्ट छोड़ता है
• हल्की और गहरी थीम, या Windows के अनुसार
• 11 भाषाएँ, Windows की भाषा अपने-आप

कोई खाता, विज्ञापन, ट्रैकिंग या नेटवर्क कनेक्शन नहीं। मुफ़्त और ओपन सोर्स (MIT लाइसेंस)।

Unity Project CleanUp एक स्वतंत्र टूल है; यह Unity Technologies से संबद्ध या उसके द्वारा समर्थित नहीं है। Unity, Unity Technologies का ट्रेडमार्क है।
```

**What's new in this version**

```text
नया: अलग-अलग Asset Store पैकेज के साथ ग्लोबल कैश पेज, हल्की थीम, 11 भाषाएँ जो बिना रीस्टार्ट के बदलती हैं, "फ़ोल्डर खोलें" बटन और स्मूद स्क्रॉलिंग। सुरक्षा सुधार: हटाते समय लिंक किए गए (junction) फ़ोल्डर अब फ़ॉलो नहीं किए जाते।
```

**Product features** (one per field)

```text
फ़ोल्डर और सबफ़ोल्डर में Unity प्रोजेक्ट खोजता है
हर प्रोजेक्ट का आकार और कैश का हिस्सा दिखाता है
एक या कई प्रोजेक्ट एक साथ साफ़ करें
ग्लोबल कैश पेज: Asset Store डाउनलोड, पैकेज कैश और लाइटिंग (GI) कैश
डाउनलोड किए Asset Store पैकेज एक-एक कर हटाएँ
प्रोजेक्ट या कैश फ़ोल्डर File Explorer में खोलें
हर हटाने से पहले पुष्टि माँगता है
Assets, Packages, ProjectSettings को कभी नहीं छूता; Unity में खुले प्रोजेक्ट छोड़ता है
हल्की और गहरी थीम, या Windows के अनुसार
11 भाषाएँ, Windows की भाषा अपने-आप
```

**Search terms** (one per field)

```text
unity cache
डिस्क सफ़ाई
डिस्क जगह
गेम डेवलपमेंट
library folder
asset store
cache cleaner
```

**Screenshot captions**

```text
hi/01-projects.png: देखें कि हर Unity प्रोजेक्ट में कितना कैश है।
hi/02-confirm.png: हर हटाने से पहले पुष्टि।
hi/03-global-caches.png: Unity के ग्लोबल कैश और अलग Asset Store पैकेज साफ़ करें।
hi/04-light-theme.png: हल्की या गहरी थीम, 11 भाषाओं में।
```


---

## Español — es

**Short description**

```text
Libera gigabytes ocupados por cachés de Unity. Encuentra todos los proyectos de una carpeta, mira cuánto es caché y limpia proyectos y cachés globales de Unity.
```

**Description**

```text
Unity llena tu disco sin avisar. Cada proyecto guarda cachés que Unity puede regenerar, y las descargas compartidas se quedan en tu perfil de usuario. Unity Project CleanUp muestra cuánto ocupan y borra lo que elijas.

Elige una carpeta y pulsa Analizar. La app encuentra todos los proyectos de Unity, también en subcarpetas.

• La limpieza ligera borra la caché de compilación (Library\Bee): scripts compilados y archivos de compilación. La siguiente compilación tarda más.
• La limpieza completa borra Library, Temp, obj y Logs. Libera más espacio; Unity reimporta el proyecto al abrirlo y se restablecen la plataforma activa y la última escena.

• Encuentra proyectos de Unity en carpetas y subcarpetas
• Muestra el tamaño de cada proyecto y cuánto es caché
• Limpia uno o varios proyectos a la vez
• Cachés globales: descargas de Asset Store, paquetes e iluminación (GI)
• Borra paquetes de Asset Store descargados uno a uno
• Abre la carpeta del proyecto o caché en el Explorador
• Pide confirmación antes de borrar
• Nunca toca Assets, Packages ni ProjectSettings; omite proyectos abiertos en Unity
• Tema claro y oscuro, o según Windows
• 11 idiomas, según el idioma de Windows

Sin cuentas, anuncios, rastreo ni conexiones de red. Gratis y de código abierto (licencia MIT).

Unity Project CleanUp es una herramienta independiente, no afiliada ni respaldada por Unity Technologies. Unity es una marca de Unity Technologies.
```

**What's new in this version**

```text
Novedades: página de cachés globales con paquetes individuales de Asset Store, tema claro, 11 idiomas que cambian sin reiniciar, botones «Abrir carpeta» y desplazamiento suave. Corrección de seguridad: al eliminar ya no se siguen las carpetas vinculadas (junction).
```

**Product features** (one per field)

```text
Encuentra proyectos de Unity en carpetas y subcarpetas
Muestra el tamaño de cada proyecto y cuánto es caché
Limpia uno o varios proyectos a la vez
Cachés globales: descargas de Asset Store, paquetes e iluminación (GI)
Borra paquetes de Asset Store descargados uno a uno
Abre la carpeta del proyecto o caché en el Explorador
Pide confirmación antes de borrar
Nunca toca Assets, Packages ni ProjectSettings; omite proyectos abiertos en Unity
Tema claro y oscuro, o según Windows
11 idiomas, según el idioma de Windows
```

**Search terms** (one per field)

```text
caché de unity
limpiar disco
liberar espacio
desarrollo de juegos
carpeta library
asset store
limpiador de caché
```

**Screenshot captions**

```text
es/01-projects.png: Mira cuánto de cada proyecto de Unity es caché.
es/02-confirm.png: Cada borrado pide confirmación.
es/03-global-caches.png: Limpia cachés globales y paquetes sueltos de Asset Store.
es/04-light-theme.png: Tema claro u oscuro, en 11 idiomas.
```


---

## Français — fr

**Short description**

```text
Libérez des gigaoctets occupés par les caches Unity. Trouvez tous les projets d’un dossier, voyez la part de cache et nettoyez projets et caches globaux Unity.
```

**Description**

```text
Unity remplit discrètement votre disque. Chaque projet garde des caches que Unity peut régénérer, et les téléchargements partagés restent dans votre profil. Unity Project CleanUp indique la place qu’ils occupent et supprime ce que vous choisissez.

Choisissez un dossier et cliquez sur Analyser. L’application trouve tous les projets Unity, sous-dossiers compris.

• Le nettoyage léger supprime le cache de build (Library\Bee) : scripts compilés et fichiers de build. Le prochain build sera plus long.
• Le nettoyage complet supprime Library, Temp, obj et Logs. Il libère le plus ; Unity réimporte le projet à la prochaine ouverture, et la plateforme active et la dernière scène sont réinitialisées.

• Trouve les projets Unity, sous-dossiers compris
• Affiche la taille de chaque projet et la part de cache
• Nettoie un ou plusieurs projets à la fois
• Caches globaux : Asset Store, paquets et éclairage (GI)
• Supprime les paquets Asset Store téléchargés un par un
• Ouvre le dossier d’un projet ou cache dans l’Explorateur
• Demande confirmation avant chaque suppression
• Ne touche jamais Assets, Packages, ProjectSettings ; ignore les projets ouverts dans Unity
• Thème clair et sombre, ou comme Windows
• 11 langues, selon la langue de Windows

Sans compte, publicité, pistage ni connexion réseau. Gratuit et open source (licence MIT).

Unity Project CleanUp est un outil indépendant, non affilié ni approuvé par Unity Technologies. Unity est une marque de Unity Technologies.
```

**What's new in this version**

```text
Nouveautés : page des caches globaux avec les paquets Asset Store un par un, thème clair, 11 langues qui changent sans redémarrer, boutons « Ouvrir le dossier » et défilement fluide. Correctif de sécurité : la suppression ne suit plus les dossiers liés (jonctions).
```

**Product features** (one per field)

```text
Trouve les projets Unity, sous-dossiers compris
Affiche la taille de chaque projet et la part de cache
Nettoie un ou plusieurs projets à la fois
Caches globaux : Asset Store, paquets et éclairage (GI)
Supprime les paquets Asset Store téléchargés un par un
Ouvre le dossier d’un projet ou cache dans l’Explorateur
Demande confirmation avant chaque suppression
Ne touche jamais Assets, Packages, ProjectSettings ; ignore les projets ouverts dans Unity
Thème clair et sombre, ou comme Windows
11 langues, selon la langue de Windows
```

**Search terms** (one per field)

```text
cache unity
nettoyage disque
libérer de l’espace
développement de jeux
dossier library
asset store
nettoyeur de cache
```

**Screenshot captions**

```text
fr/01-projects.png: Voyez la part de cache de chaque projet Unity.
fr/02-confirm.png: Chaque suppression demande confirmation.
fr/03-global-caches.png: Nettoyez les caches globaux et des paquets Asset Store.
fr/04-light-theme.png: Thème clair ou sombre, en 11 langues.
```


---

## العربية — ar

**Short description**

```text
حرّر عدة جيجابايت تشغلها ذاكرة Unity المؤقتة. اعثر على كل المشاريع في مجلد، واعرف حجم ذاكرتها المؤقتة، ونظّف المشاريع وذاكرة Unity العامة.
```

**Description**

```text
يستهلك Unity القرص بهدوء. يحتفظ كل مشروع بذاكرة مؤقتة يمكن إعادة إنشائها، وتبقى التنزيلات المشتركة في ملف المستخدم. يعرض Unity Project CleanUp حجمها ويحذف ما تختاره.

اختر مجلدًا واضغط «تحليل». يعثر التطبيق على كل مشاريع Unity بما فيها المجلدات الفرعية.

• التنظيف الخفيف يحذف ذاكرة البناء المؤقتة (Library\Bee). سيستغرق البناء التالي وقتًا أطول.
• التنظيف الكامل يحذف Library وTemp وobj وLogs ويحرر أكبر مساحة؛ يعيد Unity استيراد المشروع عند فتحه، وتُعاد منصة البناء وآخر مشهد إلى الافتراضي.

• يعثر على مشاريع Unity في المجلدات الفرعية
• يعرض حجم كل مشروع ونسبة الذاكرة المؤقتة
• ينظف مشروعًا أو عدة مشاريع معًا
• صفحة الذاكرة العامة: تنزيلات Asset Store والحزم والإضاءة (GI)
• احذف حزم Asset Store المنزلة واحدة واحدة
• يفتح مجلد المشروع أو الذاكرة في مستكشف الملفات
• يطلب التأكيد قبل كل حذف
• لا يمس Assets أو Packages أو ProjectSettings ويتخطى المشاريع المفتوحة
• سمة فاتحة وداكنة، أو حسب Windows
• 11 لغة، تتبع لغة Windows

بلا حسابات أو إعلانات أو تتبع أو اتصالات شبكية. مجاني ومفتوح المصدر (رخصة MIT).

Unity Project CleanUp أداة مستقلة غير تابعة لشركة Unity Technologies ولا معتمدة منها. Unity علامة تجارية لشركة Unity Technologies.
```

**What's new in this version**

```text
الجديد: صفحة ذاكرات التخزين المؤقت العامة مع حزم Asset Store كل على حدة، وسمة فاتحة، و11 لغة تتبدل دون إعادة التشغيل، وأزرار «فتح المجلد»، وتمرير سلس. إصلاح أمني: لم يعد الحذف يتبع المجلدات المرتبطة (junction).
```

**Product features** (one per field)

```text
يعثر على مشاريع Unity في المجلدات الفرعية
يعرض حجم كل مشروع ونسبة الذاكرة المؤقتة
ينظف مشروعًا أو عدة مشاريع معًا
صفحة الذاكرة العامة: تنزيلات Asset Store والحزم والإضاءة (GI)
احذف حزم Asset Store المنزلة واحدة واحدة
يفتح مجلد المشروع أو الذاكرة في مستكشف الملفات
يطلب التأكيد قبل كل حذف
لا يمس Assets أو Packages أو ProjectSettings ويتخطى المشاريع المفتوحة
سمة فاتحة وداكنة، أو حسب Windows
11 لغة، تتبع لغة Windows
```

**Search terms** (one per field)

```text
ذاكرة unity المؤقتة
تنظيف القرص
تحرير مساحة
تطوير الألعاب
مجلد library
asset store
unity cache
```

**Screenshot captions**

```text
ar/01-projects.png: اعرف نسبة الذاكرة المؤقتة في كل مشروع.
ar/02-confirm.png: كل حذف يطلب التأكيد أولًا.
ar/03-global-caches.png: نظّف الذاكرة العامة وحزم Asset Store المنفردة.
ar/04-light-theme.png: سمة فاتحة أو داكنة، بـ11 لغة.
```


---

## Português (Brasil) — pt-br

**Short description**

```text
Libere gigabytes ocupados por caches do Unity. Encontre todos os projetos de uma pasta, veja quanto é cache e limpe projetos e caches globais do Unity.
```

**Description**

```text
O Unity enche o disco sem avisar. Cada projeto guarda caches que o Unity pode recriar, e os downloads compartilhados ficam no seu perfil. O Unity Project CleanUp mostra quanto ocupam e apaga o que você escolher.

Escolha uma pasta e clique em Analisar. O app encontra todos os projetos Unity, inclusive em subpastas.

• A limpeza leve apaga o cache de build (Library\Bee): scripts compilados e arquivos de build. O próximo build demora mais.
• A limpeza completa apaga Library, Temp, obj e Logs. Libera mais espaço; o Unity reimporta o projeto ao abrir, e a plataforma ativa e a última cena são redefinidas.

• Encontra projetos Unity em pastas e subpastas
• Mostra o tamanho de cada projeto e quanto é cache
• Limpa um ou vários projetos de uma vez
• Caches globais: Asset Store, pacotes e iluminação (GI)
• Apaga pacotes baixados da Asset Store um a um
• Abre a pasta do projeto ou cache no Explorador
• Pede confirmação antes de apagar
• Nunca altera Assets, Packages ou ProjectSettings; ignora projetos abertos no Unity
• Tema claro e escuro, ou igual ao Windows
• 11 idiomas, conforme o idioma do Windows

Sem contas, anúncios, rastreamento ou conexões de rede. Gratuito e de código aberto (licença MIT).

Unity Project CleanUp é uma ferramenta independente, sem afiliação ou endosso da Unity Technologies. Unity é uma marca da Unity Technologies.
```

**What's new in this version**

```text
Novidades: página de caches globais com pacotes individuais da Asset Store, tema claro, 11 idiomas que mudam sem reiniciar, botões "Abrir pasta" e rolagem suave. Correção de segurança: a exclusão não segue mais pastas vinculadas (junction).
```

**Product features** (one per field)

```text
Encontra projetos Unity em pastas e subpastas
Mostra o tamanho de cada projeto e quanto é cache
Limpa um ou vários projetos de uma vez
Caches globais: Asset Store, pacotes e iluminação (GI)
Apaga pacotes baixados da Asset Store um a um
Abre a pasta do projeto ou cache no Explorador
Pede confirmação antes de apagar
Nunca altera Assets, Packages ou ProjectSettings; ignora projetos abertos no Unity
Tema claro e escuro, ou igual ao Windows
11 idiomas, conforme o idioma do Windows
```

**Search terms** (one per field)

```text
cache do unity
limpeza de disco
liberar espaço
desenvolvimento de jogos
pasta library
asset store
limpar cache
```

**Screenshot captions**

```text
pt-br/01-projects.png: Veja quanto de cada projeto Unity é cache.
pt-br/02-confirm.png: Cada exclusão pede confirmação.
pt-br/03-global-caches.png: Limpe caches globais e pacotes avulsos da Asset Store.
pt-br/04-light-theme.png: Tema claro ou escuro, em 11 idiomas.
```


---

## 日本語 — ja

**Short description**

```text
Unity のキャッシュが使う数 GB を解放。フォルダー内の全プロジェクトを探し、キャッシュ量を確認して、プロジェクトとグローバルキャッシュをクリーンします。
```

**Description**

```text
Unity は知らないうちにディスクを使います。各プロジェクトには再生成できるキャッシュがあり、共有ダウンロードはユーザープロファイルに残ります。Unity Project CleanUp は使用量を表示し、選んだものを削除します。

フォルダーを選んで「分析」を押すと、サブフォルダーを含むすべての Unity プロジェクトを見つけます。

• 軽いクリーンはビルドキャッシュ (Library\Bee) を削除します。次のビルドは長くなります。
• 完全クリーンは Library、Temp、obj、Logs を削除します。最も多く空きますが、次に開くと再インポートされ、ビルドプラットフォームと最後のシーンがリセットされます。

• サブフォルダーを含めて Unity プロジェクトを検出
• プロジェクトのサイズとキャッシュの割合を表示
• 1 件または複数をまとめてクリーン
• グローバルキャッシュ：Asset Store、パッケージ、ライティング (GI)
• ダウンロードした Asset Store パッケージを個別に削除
• プロジェクトやキャッシュのフォルダーをエクスプローラーで開く
• 削除の前に必ず確認
• Assets、Packages、ProjectSettings は変更せず、使用中のプロジェクトはスキップ
• ライト/ダークテーマ、または Windows の設定に従う
• 11 言語対応、Windows の言語に自動追従

アカウント、広告、追跡、通信はありません。無料のオープンソース（MIT ライセンス）。

Unity Project CleanUp は独立したツールであり、Unity Technologies とは提携・承認関係にありません。Unity は Unity Technologies の商標です。
```

**What's new in this version**

```text
新機能: Asset Store パッケージを個別に削除できるグローバルキャッシュページ、ライトテーマ、再起動なしで切り替えられる 11 言語、「フォルダーを開く」ボタン、スムーズスクロール。安全性の修正: 削除時にリンクされた (ジャンクション) フォルダーをたどらなくなりました。
```

**Product features** (one per field)

```text
サブフォルダーを含めて Unity プロジェクトを検出
プロジェクトのサイズとキャッシュの割合を表示
1 件または複数をまとめてクリーン
グローバルキャッシュ：Asset Store、パッケージ、ライティング (GI)
ダウンロードした Asset Store パッケージを個別に削除
プロジェクトやキャッシュのフォルダーをエクスプローラーで開く
削除の前に必ず確認
Assets、Packages、ProjectSettings は変更せず、使用中のプロジェクトはスキップ
ライト/ダークテーマ、または Windows の設定に従う
11 言語対応、Windows の言語に自動追従
```

**Search terms** (one per field)

```text
unity キャッシュ
ディスク クリーンアップ
空き容量
ゲーム開発
library フォルダー
asset store
キャッシュ削除
```

**Screenshot captions**

```text
ja/01-projects.png: 各 Unity プロジェクトのキャッシュ量がわかります。
ja/02-confirm.png: 削除の前に必ず確認します。
ja/03-global-caches.png: グローバルキャッシュと Asset Store パッケージを整理。
ja/04-light-theme.png: ライトまたはダークテーマ、11 言語に対応。
```


---

## Deutsch — de

**Short description**

```text
Gib Gigabytes frei, die Unity-Caches belegen. Finde alle Projekte in einem Ordner, sieh den Cache-Anteil und bereinige Projekte und globale Unity-Caches.
```

**Description**

```text
Unity füllt unbemerkt die Festplatte. Jedes Projekt hat Caches, die Unity neu erzeugen kann, und gemeinsame Downloads liegen im Benutzerprofil. Unity Project CleanUp zeigt den Platzbedarf und löscht, was du auswählst.

Ordner wählen und auf Analysieren klicken. Die App findet alle Unity-Projekte, auch in Unterordnern.

• Die leichte Bereinigung löscht den Build-Cache (Library\Bee): kompilierte Skripte und Build-Dateien. Der nächste Build dauert länger.
• Die komplette Bereinigung löscht Library, Temp, obj und Logs. Sie gibt am meisten frei; Unity importiert beim nächsten Öffnen neu, aktive Build-Plattform und letzte Szene werden zurückgesetzt.

• Findet Unity-Projekte auch in Unterordnern
• Zeigt Größe und Cache-Anteil jedes Projekts
• Bereinigt ein oder mehrere Projekte gleichzeitig
• Globale Caches: Asset-Store-Downloads, Pakete, Beleuchtung (GI)
• Heruntergeladene Asset-Store-Pakete einzeln löschen
• Öffnet Projekt- oder Cache-Ordner im Explorer
• Fragt vor jedem Löschen nach
• Rührt Assets, Packages, ProjectSettings nie an; überspringt in Unity geöffnete Projekte
• Helles und dunkles Design oder wie Windows
• 11 Sprachen, passend zur Windows-Sprache

Keine Konten, Werbung, Tracking oder Netzwerkverbindungen. Kostenlos und Open Source (MIT-Lizenz).

Unity Project CleanUp ist ein unabhängiges Tool und weder mit Unity Technologies verbunden noch von ihr unterstützt. Unity ist eine Marke von Unity Technologies.
```

**What's new in this version**

```text
Neu: Seite für globale Caches mit einzelnen Asset-Store-Paketen, helles Design, 11 Sprachen, die ohne Neustart wechseln, Schaltflächen „Ordner öffnen“ und sanftes Scrollen. Sicherheitskorrektur: Beim Löschen werden verknüpfte Ordner (Junctions) nicht mehr verfolgt.
```

**Product features** (one per field)

```text
Findet Unity-Projekte auch in Unterordnern
Zeigt Größe und Cache-Anteil jedes Projekts
Bereinigt ein oder mehrere Projekte gleichzeitig
Globale Caches: Asset-Store-Downloads, Pakete, Beleuchtung (GI)
Heruntergeladene Asset-Store-Pakete einzeln löschen
Öffnet Projekt- oder Cache-Ordner im Explorer
Fragt vor jedem Löschen nach
Rührt Assets, Packages, ProjectSettings nie an; überspringt in Unity geöffnete Projekte
Helles und dunkles Design oder wie Windows
11 Sprachen, passend zur Windows-Sprache
```

**Search terms** (one per field)

```text
unity cache
festplatte bereinigen
speicherplatz freigeben
spieleentwicklung
library ordner
asset store
cache cleaner
```

**Screenshot captions**

```text
de/01-projects.png: Sieh, wie viel jedes Unity-Projekts Cache ist.
de/02-confirm.png: Jedes Löschen wird vorher bestätigt.
de/03-global-caches.png: Globale Caches und einzelne Asset-Store-Pakete bereinigen.
de/04-light-theme.png: Helles oder dunkles Design, in 11 Sprachen.
```


---

## 한국어 — ko

**Short description**

```text
Unity 캐시가 차지한 수 GB의 공간을 확보하세요. 폴더의 모든 프로젝트를 찾아 캐시 크기를 확인하고 프로젝트와 Unity 전역 캐시를 정리합니다.
```

**Description**

```text
Unity는 조용히 디스크를 채웁니다. 프로젝트마다 다시 만들 수 있는 캐시가 있고 공유 다운로드는 사용자 프로필에 남습니다. Unity Project CleanUp은 사용량을 보여 주고 선택한 항목을 삭제합니다.

폴더를 선택하고 "분석"을 누르면 하위 폴더를 포함한 모든 Unity 프로젝트를 찾습니다.

• 가벼운 정리는 빌드 캐시(Library\Bee)를 삭제합니다. 다음 빌드가 오래 걸립니다.
• 전체 정리는 Library, Temp, obj, Logs를 삭제합니다. 가장 많이 확보하며, 다음에 열 때 다시 가져오고 활성 빌드 플랫폼과 마지막 씬이 초기화됩니다.

• 하위 폴더까지 Unity 프로젝트 검색
• 프로젝트 크기와 캐시 비율 표시
• 하나 또는 여러 프로젝트를 한 번에 정리
• 전역 캐시: Asset Store 다운로드, 패키지, 라이팅(GI)
• 다운로드한 Asset Store 패키지를 하나씩 삭제
• 프로젝트나 캐시 폴더를 파일 탐색기에서 열기
• 삭제 전에 항상 확인
• Assets, Packages, ProjectSettings는 건드리지 않고 열린 프로젝트는 건너뜀
• 밝은/어두운 테마 또는 Windows 설정 따르기
• 11개 언어, Windows 언어 자동 적용

계정, 광고, 추적, 네트워크 연결이 없습니다. 무료 오픈 소스(MIT 라이선스).

Unity Project CleanUp은 독립 도구이며 Unity Technologies와 제휴하거나 보증받지 않았습니다. Unity는 Unity Technologies의 상표입니다.
```

**What's new in this version**

```text
새 기능: Asset Store 패키지를 하나씩 삭제할 수 있는 전역 캐시 페이지, 밝은 테마, 다시 시작하지 않고 바꾸는 11개 언어, "폴더 열기" 버튼, 부드러운 스크롤. 보안 수정: 삭제할 때 연결된(정션) 폴더를 더 이상 따라가지 않습니다.
```

**Product features** (one per field)

```text
하위 폴더까지 Unity 프로젝트 검색
프로젝트 크기와 캐시 비율 표시
하나 또는 여러 프로젝트를 한 번에 정리
전역 캐시: Asset Store 다운로드, 패키지, 라이팅(GI)
다운로드한 Asset Store 패키지를 하나씩 삭제
프로젝트나 캐시 폴더를 파일 탐색기에서 열기
삭제 전에 항상 확인
Assets, Packages, ProjectSettings는 건드리지 않고 열린 프로젝트는 건너뜀
밝은/어두운 테마 또는 Windows 설정 따르기
11개 언어, Windows 언어 자동 적용
```

**Search terms** (one per field)

```text
unity 캐시
디스크 정리
공간 확보
게임 개발
library 폴더
asset store
캐시 정리
```

**Screenshot captions**

```text
ko/01-projects.png: Unity 프로젝트마다 캐시가 얼마인지 확인하세요.
ko/02-confirm.png: 모든 삭제는 먼저 확인합니다.
ko/03-global-caches.png: 전역 캐시와 개별 Asset Store 패키지를 정리하세요.
ko/04-light-theme.png: 밝은 테마나 어두운 테마, 11개 언어 지원.
```
