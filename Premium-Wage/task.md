Design and implement a program for calculating the premium wage. Whether a worker\
receives a premium wage depends on their output per shift of 8 hours.\
If they fall below the normal output, they receive only the base wage.

If the worker produces more pieces and exceeds the normal output (e.g. 150), they are\
rewarded with a tiered premium model. For every 10 pieces (one tier), the premium\
is 0.2 cents. The base wage shall be €5 per hour.

Input: Number of pieces

Output: Total wage and premium

In the case of a premium (actual output > normal output), the calculation formula is\
as follows: base wage + premiumPerTier x INTEGER[(actual output - normal output) / quantityPerTier]
