#!/bin/bash

for i in $(seq -f '%02g' 1 6); do
  echo Day $i
  gforth "day$i.fs" < "day$i.in"
  echo
done
