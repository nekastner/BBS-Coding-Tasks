In GPS devices and GPS software products, it is often possible to enter GPS coordinates\
as well as an address. Various formats are available for entering GPS coordinates:\
Degrees and decimal minutes (N48° 10.94017 E16° 21.62083), degrees, minutes and\
seconds (N 48°10'56.41" E 16°21'37.25") and decimal degrees.

To convert decimal minutes (here: 10.94017) to seconds, the value after the\
decimal point (here: 0.94017) is multiplied by 60 (resulting in 56.41").

Design and implement a program that calculates the seconds value after a decimal minute\
(e.g. 21.62083) has been entered. Tip: To determine the value after the decimal point,\
both the basic arithmetic operations and the System.Math.Truncate function are helpful.
