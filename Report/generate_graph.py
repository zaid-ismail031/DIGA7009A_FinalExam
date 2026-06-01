import matplotlib.pyplot as plt
import matplotlib
matplotlib.use( "Agg" )

depths = [1, 2, 3, 4, 5, 6, 7]

empty_minimax = [7, 56, 399, 2800, 19607, 137256, 960792]
empty_ab      = [7, 56, 187,  624,  2209,   7112,  22022]

rand1_minimax = [7, 56, 399, 2800, 19233, 133437, 894575]
rand1_ab      = [7, 56, 199,  835,  2309,   8116,  23060]

rand2_minimax = [7, 42, 286, 1518,  9900,  52677, 334751]
rand2_ab      = [7, 42, 167,  464,  1289,   2538,   7591]

rand3_minimax = [7, 56, 398, 2597, 16717, 101898, 614244]
rand3_ab      = [7, 56, 201,  883,  2262,   7289,  18673]

empty_pruning = [0.00, 0.00, 53.13, 77.71, 88.73, 94.82, 97.71]
rand1_pruning = [0.00, 0.00, 50.13, 70.18, 87.99, 93.92, 97.42]
rand2_pruning = [0.00, 0.00, 41.61, 69.43, 86.98, 95.18, 97.73]
rand3_pruning = [0.00, 0.00, 49.50, 66.00, 86.47, 92.85, 96.96]

plt.figure( figsize=(8, 5) )
plt.semilogy( depths, empty_minimax, "o-",  linewidth=2, label="Empty Board" )
plt.semilogy( depths, rand1_minimax, "s--", linewidth=2, label="Mid-Game (8 moves)" )
plt.semilogy( depths, rand2_minimax, "^--", linewidth=2, label="Mid-Game (12 moves)" )
plt.semilogy( depths, rand3_minimax, "D--", linewidth=2, label="Mid-Game (16 moves)" )
plt.xlabel( "Search Depth", fontsize=12 )
plt.ylabel( "Nodes Explored (log scale)", fontsize=12 )
plt.title( "Minimax Node Expansions vs Search Depth", fontsize=14 )
plt.xticks( depths )
plt.legend( fontsize=10 )
plt.grid( True, alpha=0.3, which="both" )
plt.tight_layout()
plt.savefig( "figures/minimax_nodes.png", dpi=200 )
plt.savefig( "figures/minimax_nodes.pdf" )

plt.figure( figsize=(8, 5) )
plt.semilogy( depths, empty_ab, "o-",  linewidth=2, label="Empty Board" )
plt.semilogy( depths, rand1_ab, "s--", linewidth=2, label="Mid-Game (8 moves)" )
plt.semilogy( depths, rand2_ab, "^--", linewidth=2, label="Mid-Game (12 moves)" )
plt.semilogy( depths, rand3_ab, "D--", linewidth=2, label="Mid-Game (16 moves)" )
plt.xlabel( "Search Depth", fontsize=12 )
plt.ylabel( "Nodes Explored (log scale)", fontsize=12 )
plt.title( "Alpha-Beta Node Expansions vs Search Depth", fontsize=14 )
plt.xticks( depths )
plt.legend( fontsize=10 )
plt.grid( True, alpha=0.3, which="both" )
plt.tight_layout()
plt.savefig( "figures/alphabeta_nodes.png", dpi=200 )
plt.savefig( "figures/alphabeta_nodes.pdf" )

plt.figure( figsize=(8, 5) )
plt.semilogy( depths, empty_minimax, "o-",  linewidth=2, color="tab:red",  label="Minimax" )
plt.semilogy( depths, empty_ab,      "o-",  linewidth=2, color="tab:blue", label="Alpha-Beta" )
plt.fill_between( depths, empty_ab, empty_minimax, alpha=0.15, color="tab:orange", label="Nodes pruned" )
plt.xlabel( "Search Depth", fontsize=12 )
plt.ylabel( "Nodes Explored (log scale)", fontsize=12 )
plt.title( "Minimax vs Alpha-Beta: Empty Board", fontsize=14 )
plt.xticks( depths )
plt.legend( fontsize=10 )
plt.grid( True, alpha=0.3, which="both" )
plt.tight_layout()
plt.savefig( "figures/minimax_vs_alphabeta.png", dpi=200 )
plt.savefig( "figures/minimax_vs_alphabeta.pdf" )

plt.figure( figsize=(8, 5) )
plt.plot( depths, empty_pruning, "o-",  linewidth=2, label="Empty Board" )
plt.plot( depths, rand1_pruning, "s--", linewidth=2, label="Mid-Game (8 moves)" )
plt.plot( depths, rand2_pruning, "^--", linewidth=2, label="Mid-Game (12 moves)" )
plt.plot( depths, rand3_pruning, "D--", linewidth=2, label="Mid-Game (16 moves)" )
plt.xlabel( "Search Depth", fontsize=12 )
plt.ylabel( "Pruning Efficiency (%)", fontsize=12 )
plt.title( "Alpha-Beta Pruning Efficiency vs Search Depth", fontsize=14 )
plt.xticks( depths )
plt.ylim( -5, 105 )
plt.legend( fontsize=10 )
plt.grid( True, alpha=0.3 )
plt.tight_layout()
plt.savefig( "figures/pruning_efficiency.png", dpi=200 )
plt.savefig( "figures/pruning_efficiency.pdf" )
