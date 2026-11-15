from ast import main
from insertionsort import insertionsort
def bucketsort(tab):
    if not tab:
        return []
    k = len(tab)
    mn,mx = min(tab),max(tab)
    zakres = mx - mn + 1
    buc =[[] for _ in range(k)]
    for x in tab:
        buc[(x-mn) * k // zakres].append(x)
    for b in buc:
        insertionsort(b)
    return [x for b in buc for x in b]


if __name__ == "__main__":
    print(bucketsort([0,0,5,5,2,1,1,9,8]))

