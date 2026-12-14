class Node:
    def __init__(self, key):
        self.key = key
        self.left = None
        self.right = None


def insert(root, key):
    if root is None:
        return Node(key)
    if key < root.key:
        root.left = insert(root.left, key)
    else:
        root.right = insert(root.right, key)
    return root


def create_drzewo(klucze):
    root = None
    for k in klucze:
        root = insert(root, k)
    return root


def inorder(root):
    if root is None:
        return
    inorder(root.left)
    print(root.key, end=" ")
    inorder(root.right)


drzewo = create_drzewo([50, 30, 70, 20, 40, 60, 80])
inorder(drzewo)  # 20 30 40 50 60 70 80
