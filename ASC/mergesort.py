#https://claude.ai/chat/180f5c67-67d5-4897-bdee-9ad4ad7692b0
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



if __name__ == "__main__":
    print(mergesort([5,5,3,4,5,7,6,2,1,0]))
