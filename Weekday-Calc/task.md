Design and implement a program that calculates the weekday for a date\
using Zeller's formula. After entering year, month and day (all as\
numbers), the following formula is applied:

h = (q + [(m + 1) * 26 / 10] + K + [K / 4] + [J / 4] - 2 * J) mod 7

h is the calculated weekday, where 1 stands for Sunday, 2 for Monday, etc.\
q = day, k = last two digits of the 4-digit year, j = century number\
The following conditions apply: If the month is January or February, then\
an m of 13 applies for January and an m of 14 for February, since these months are counted\
as part of the previous year. If h is negative, 7 is added.

Output: Weekday as text (Sunday, Monday, etc.)
