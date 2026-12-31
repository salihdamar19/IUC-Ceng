def find_min(root):
    if root is None:
        return None
    if root.left is None:
        return root.data
    return find_min(root.left)

def find_max(root):
    if root is None:
        return None
    if root.right is None:
        return root.data
    return find_max(root.right)