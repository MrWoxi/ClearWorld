# ClearWorld

В этом учебном проекте я разбирался, как собрать дом из небольших модулей. Игрок выбирает место для постройки, а форма здания меняется в зависимости от того, что уже стоит рядом.

[![Сборка дома в ClearWorld](https://mrwoxi.github.io/posters/02.jpg)](https://mrwoxi.github.io/video/02.mp4)

[Сборка дома · 1:31](https://mrwoxi.github.io/video/02.mp4) · [Соединение стен · 0:34](https://mrwoxi.github.io/video/07.mp4) · [Соседние модули · 0:27](https://mrwoxi.github.io/video/08.mp4)

## Как это устроено

**Сетка и правила.** Я экспериментировал с тем, как описать соседство модулей. Когда игрок добавляет или убирает часть дома, нужно заново подобрать подходящие элементы вокруг изменённой ячейки. Логика находится в [BuildGrid](Assets/Scripts/BuildGrid.cs) и [BuildRules](Assets/Scripts/BuildRules.cs).

**Цвет и материалы.** В [Shader Graph](Assets/Visual/Materials) я подбирал цвета блоков и поверхности. Отдельно работал над [фоном](Assets/Visual/FullScreenShader), чтобы силуэт постройки хорошо читался с разных ракурсов.

**Отклик на действия.** В [VFX Graph](Assets/Visual/VFX) сделал эффекты строительства и разрушения. Подбирал момент появления частиц и звука. Когда игрок быстро менял одну ячейку, старый эффект иногда срабатывал поверх новой постройки. Для таких случаев я добавил проверку версии ячейки.

В итоге получился тестовый прототип свободного строительства. Больше всего времени я уделил тому, как дом перестраивается после каждого клика. Работа над правилами выбора модулей осталась незавершённой.

## Ветки

- [main](https://github.com/MrWoxi/ClearWorld/tree/main) содержит основной прототип.
- [TestNewAnimation](https://github.com/MrWoxi/ClearWorld/tree/TestNewAnimation) показывает более ранний этап работы над движением блоков и звуком.
- [VFX_Testing](https://github.com/MrWoxi/ClearWorld/tree/VFX_Testing) и [Boom](https://github.com/MrWoxi/ClearWorld/tree/Boom) сохранил для сравнения вариантов эффектов.

## Запуск

Открой папку проекта из ветки `main` в Unity Hub с редактором **6000.6.3f1**. После импорта открой `Assets/Scenes/SampleScene.unity` и нажми Play.

Часть звуков взята из библиотеки Osabisi. [Условия использования](Assets/Sounde/Audio_3/readme_EN.txt).

[Другие эксперименты в Unity](https://mrwoxi.github.io/)
