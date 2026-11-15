def radixsort(tab):
    if not tab:
        return []
    m = max(tab)
    exp = 1
    while m // exp > 0:
        buckets = [[]for _ in range(10)]
        for x in tab:
            buckets[(x // exp) % 10].append(x)
        tab = [x for b in buckets for x in b]
        exp *= 10
    return tab


if __name__ == "__main__":
    print(radixsort([5,4,4,2,5,1,51,53,52]))
