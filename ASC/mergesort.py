# https://claude.ai/chat/180f5c67-67d5-4897-bdee-9ad4ad7692b0
def mergesort(tab):
    if len(tab) <= 1:
        return tab
    srodek = len(tab) // 2
    l = mergesort(tab[:srodek]) 
    p = mergesort(tab[srodek:]) 
    w = []
    while l and p:
        if l <= p:
            w.append(l.pop(0))
        else:
            w.append(p.pop(0))
    return w + l + p
# O(n^2)
def mergesort2(tab):
    if len(tab) <= 1:
        return tab
    srodek = len(tab) // 2
    l = mergesort2(tab[:srodek])
    p = mergesort2(tab[srodek:])
    w = []
    i = j = 0
    while i < len(l) and j < len(p):
        if l[i] <= p[j]:
            w.append(l[i])
            i += 1
        else:
            w.append(p[j])
            j += 1
    return w + l[i:] + p[j:]
# O(n log n)
if __name__ == "__main__":
    print(mergesort([5,5,3,4,5,7,6,2,1,0]))
    print(mergesort2([5,5,3,4,5,7,6,2,1,0]))
