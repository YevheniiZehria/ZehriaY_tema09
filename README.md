# ZehriaY_tema09
1. Texturare cu Imagini cu Transparență și Fără
Fără transparență (imagini RGB/JPEG), imaginea acoperă complet suprafața obiectului, toți pixelii texturii fiind opaci, iar culoarea finală rezultă din interacțiunea cu iluminarea. Cu transparență (imagini RGBA/PNG), se include un canal alpha care definește opacitatea, permițând ca anumite părți ale obiectului să pară transparente. Obiectul texturat va afișa partea din spatele lui (alte obiecte sau fundalul) în zonele cu alpha sub 1.0, dar acest efect necesită activarea amestecării (blending) în OpenGL.

2. Formate de Imagine Aplicabile în Texturare în OpenGL
OpenGL lucrează cu formatul intern al datelor (de obicei GL_RGB sau GL_RGBA), dar datele sunt încărcate din fișiere folosind biblioteci externe. Formatele de imagine sursă frecvent utilizate includ PNG, excelent pentru texturi care necesită transparență și compresie fără pierderi, JPEG/JPG, ideal pentru texturi fără transparență și detalii fotografice, și TGA sau DDS (pentru texturi comprimate hardware).

3. Modificarea Culorii Obiectului Texturat
Efectul manipulării culorii obiectului subiacent depinde de modul de texturare setat: în modul de Modulare (GL_MODULATE), culoarea texturii este înmulțită cu culoarea obiectului, făcând ca schimbarea culorii obiectului să acționeze ca un filtru de nuanțare aplicat peste textură. În modul de Înlocuire (GL_REPLACE), textura înlocuiește complet culoarea obiectului, astfel încât modificarea culorii obiectului nu are niciun efect vizibil asupra culorii finale a fragmentului.

4. Deosebiri Între Scena cu Iluminare Activată și Dezactivată
Când iluminarea este dezactivată (glDisable(GL_LIGHTING)), obiectul texturat apare cu o luminozitate uniformă și fără umbre, rezultând o scenă nerealistă sau plată. Culoarea finală este dată doar de textură și de culoarea obiectului. În schimb, când iluminarea este activată (glEnable(GL_LIGHTING)), obiectul prezintă variații de luminozitate (tonuri închise/deschise) și umbre, simulând interacțiunea cu sursele de lumină. Culoarea finală este dată de culoarea texturii modificată de modelul de iluminare (ambientă, difuză, speculară), conferind scenei profunzime și realism.