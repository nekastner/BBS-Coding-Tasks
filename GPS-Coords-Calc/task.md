In GPS-Geräten und GPS-Softwareprodukten können neben einer Adresse oft auch GPS-\
Koordinaten eingegeben werden. Für die Eingabe von GPS-Koordinaten stehen verschiedene\
Formate zur Verfügung: Grad und Dezimalminuten (N48° 10.94017 E16° 21.62083), Grad,\
Minuten und Sekunde (N 48°10'56,41" O 16°21'37,25") und Dezimalgrad.

Um von Dezimalminuten (hier: 10,94017) in Sekunden umzurechnen, wird der Wert nach\
dem Komma (hier: 0,94017) mit dem Wert 60 multipliziert (ergibt 56,41").

Entwerfen und implementieren Sie ein Programm, welches nach Eingabe einer Dezimalminute\
(z.B. 21,62083) den Sekundenwert berechnet. Tipp: Um den Wert nach dem Komma zu\
ermitteln, helfen sowohl die Grundrechenarten als auch die System.Math.Truncate Funktion.
