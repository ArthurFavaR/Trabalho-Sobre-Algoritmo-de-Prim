using System;
using System.Collections.Generic;
using System.Linq;

public class PrimAlgorithm {
    // Representa um peso "infinito" para arestas inexistentes ou não alcançadas
    private const int Infinity = int.MaxValue;

    /// <summary>
    /// Implementa o Algoritmo de Prim para encontrar a Árvore Geradora Mínima (AGM).
    /// </summary>
    /// <param name="graph">Matriz de adjacência onde graph[i, j] é o peso da aresta entre i e j.</param>
    /// <returns>Uma lista de arestas que compõem a AGM.</returns>
    public static List<(int u, int v, int weight)> FindMinimumSpanningTree(int[,] graph) {
        int numVertices = graph.GetLength(0);
        if (numVertices == 0) {
            return new List<(int u, int v, int weight)>();
        }

        // 1. Estruturas de dados para rastrear o estado
        
        // key[i]: Armazena o menor peso de aresta conectando o vértice i à árvore em construção.
        int[] key = new int[numVertices];
        
        // parent[i]: Armazena o predecessor do vértice i na AGM. Usado para reconstruir a árvore.
        int[] parent = new int[numVertices];
        
        // inMST[i]: Booleano que indica se o vértice i já foi incluído na AGM.
        bool[] inMST = new bool[numVertices];

        // 2. Inicialização
        for (int i = 0; i < numVertices; i++) {
            key[i] = Infinity;
            parent[i] = -1; // -1 indica que não há pai (ainda não conectado)
            inMST[i] = false;
        }

        // Começa pelo vértice 0
        key[0] = 0; 

        // A AGM terá numVertices - 1 arestas
        for (int count = 0; count < numVertices - 1; count++) {
            // 3. Seleção: Encontra o vértice com o menor 'key' que ainda não está na AGM
            int u = GetMinKeyVertex(key, inMST, numVertices);

            // Marca o vértice selecionado como incluído na AGM
            inMST[u] = true;

            // 4. Atualização (Relaxamento) dos vizinhos
            for (int v = 0; v < numVertices; v++) {
                // Condições para atualização:
                // a) Existe uma aresta entre u e v (peso não é 0 e não é Infinity, se 0 significar "sem aresta")
                // b) v ainda não está na AGM
                // c) O peso da aresta (u, v) é menor que o custo atual de v (key[v])
                int weight = graph[u, v];
                
                if (weight != 0 && !inMST[v] && weight < key[v]) {
                    parent[v] = u;
                    key[v] = weight;
                }
            }
        }

        // 5. Construção do Resultado (Lista de Arestas da AGM)
        List<(int u, int v, int weight)> mstEdges = new List<(int u, int v, int weight)>();
        for (int i = 1; i < numVertices; i++) { // Começa em 1, pois o 0 é a raiz e não tem aresta 'parent' válida
            // Aresta é (parent[i], i) com peso key[i]
            mstEdges.Add((parent[i], i, key[i]));
        }

        return mstEdges;
    }

    /// <summary>
    /// Função auxiliar para encontrar o vértice com a menor chave (key) que ainda não está na AGM.
    /// Esta função contribui para a complexidade O(V^2) da implementação.
    /// </summary>
    private static int GetMinKeyVertex(int[] key, bool[] inMST, int numVertices) {
        int min = Infinity;
        int minIndex = -1;

        for (int v = 0; v < numVertices; v++) {
            if (!inMST[v] && key[v] < min) {
                min = key[v];
                minIndex = v;
            }
        }
        return minIndex;
    }

    // --- Exemplo de Uso ---
    public static void Main(string[] args) {
        // Exemplo de Grafo (Matriz de Adjacência)
        // Vértices: 0, 1, 2, 3, 4
        // O peso 0 indica a ausência de uma aresta (ou a conexão de um nó consigo mesmo)
        int[,] graph = new int[,] {
            // 0  1  2  3  4
            { 0, 2, 0, 6, 0 }, // 0
            { 2, 0, 3, 8, 5 }, // 1
            { 0, 3, 0, 0, 7 }, // 2
            { 6, 8, 0, 0, 9 }, // 3
            { 0, 5, 7, 9, 0 }  // 4
        };

        Console.WriteLine("Executando Algoritmo de Prim...");
        var mst = FindMinimumSpanningTree(graph);

        Console.WriteLine("\n--- Árvore Geradora Mínima (AGM) ---");
        int totalWeight = 0;
        
        Console.WriteLine("Arestas:");
        foreach (var edge in mst) {
            Console.WriteLine($"Vértice {edge.u} -- Vértice {edge.v} (Peso: {edge.weight})");
            totalWeight += edge.weight;
        }

        Console.WriteLine($"\nCusto Total da AGM: {totalWeight}");
    }
}