//*****************************************************************************
//** 49. Group Anagrams                                             leetcode **
//*****************************************************************************
//** Six strings walked into a hash one day,                                 **
//** All jumbled inside in a scrambled way.                                  **
//** Sorted the letters and tossed in a way,                                 **
//** Keys grouped together, to soave the day                                 **
//*****************************************************************************

/**
 * Return an array of arrays of size *returnSize.
 * The sizes of the arrays are returned as *returnColumnSizes array.
 * Note: Both returned array and *columnSizes array must be malloced, assume caller calls free().
 */
#define HASH_SIZE 10007 

typedef struct Node
{
    char *key;       
    char **group;    
    int groupSize;       
    int capacity;         
    struct Node *next;  
} Node;

unsigned int hashString(const char *str)
{
    unsigned int hash = 5381;
    int c;
    while ((c = *str++))
        hash = ((hash << 5) + hash) + c; // hash * 33 + c
    return hash % HASH_SIZE;
}

char *sortedKey(const char *str)
{
    int len = strlen(str);
    char *sorted = strdup(str);
    qsort(sorted, len, sizeof(char), (int (*)(const void *, const void *))strcmp);
    return sorted;
}

char ***groupAnagrams(char **strs, int strsSize, int *returnSize, int **returnColumnSizes)
{
    if (strsSize == 0)
    {
        *returnSize = 0;
        *returnColumnSizes = NULL;
        return NULL;
    }

    Node *hashTable[HASH_SIZE] = {0};

    for (int i = 0; i < strsSize; i++)
    {
        char *key = sortedKey(strs[i]);
        unsigned int h = hashString(key);

        Node *node = hashTable[h];
        Node *prev = NULL;
        while (node)
        {
            if (strcmp(node->key, key) == 0)
                break;
            prev = node;
            node = node->next;
        }

        if (!node)
        {
            node = (Node *)malloc(sizeof(Node));
            node->key = key;
            node->group = (char **)malloc(4 * sizeof(char *));
            node->groupSize = 0;
            node->capacity = 4;
            node->next = NULL;
            if (prev)
                prev->next = node;
            else
                hashTable[h] = node;
        }
        else
            free(key);

        if (node->groupSize == node->capacity)
        {
            node->capacity *= 2;
            node->group = (char **)realloc(node->group, node->capacity * sizeof(char *));
        }

        node->group[node->groupSize++] = strs[i];
    }

    int totalGroups = 0;
    for (int i = 0; i < HASH_SIZE; i++)
    {
        for (Node *node = hashTable[i]; node; node = node->next)
            totalGroups++;
    }

    *returnSize = totalGroups;
    *returnColumnSizes = (int *)malloc(totalGroups * sizeof(int));
    char ***result = (char ***)malloc(totalGroups * sizeof(char **));

    int idx = 0;
    for (int i = 0; i < HASH_SIZE; i++)
    {
        for (Node *node = hashTable[i]; node; node = node->next)
        {
            (*returnColumnSizes)[idx] = node->groupSize;
            result[idx] = (char **)malloc(node->groupSize * sizeof(char *));
            for (int j = 0; j < node->groupSize; j++)
                result[idx][j] = node->group[j];
            idx++;
        }
    }

    return result;
}