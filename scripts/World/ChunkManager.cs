using Godot;
using System.Collections.Generic;

public partial class ChunkManager : Node
{
    public const int CHUNK_SIZE = 8192;

    [Export] private Node2D ChunksRoot;
    [Export] private int LoadRadius = 1;
    [ExportGroup("Chunk Scenes")]
    [Export] private PackedScene Chunk00;
    [Export] private PackedScene Chunk10;
    private readonly Dictionary<Vector2I, WorldChunk> loadedChunks = new();
    private Vector2I currentPlayerChunk = new Vector2I(int.MinValue, int.MinValue);
    private PlayerObject Player;

    public override void _Ready()
    {
        Player = PlayerEventBus.Instance.GetPlayerObject();
        LoadChunk(new Vector2I(0, 0));
    }

    public override void _Process(double delta)
    {
        if (Player == null || !IsInstanceValid(Player))
            return;

        Vector2I playerChunk = GetChunkCoordinate(Player.GlobalPosition);

        if (playerChunk != currentPlayerChunk)
        {
            currentPlayerChunk = playerChunk;
            OnPlayerEnteredChunk(playerChunk);
        }
    }

    private void LoadChunk(Vector2I coordinate)
    {
        if (loadedChunks.ContainsKey(coordinate))
            return;

        PackedScene scene = null;
        switch (coordinate)
        {
            case Vector2I(0, 0):
                scene = Chunk00;
                break;

            case Vector2I(1, 0):
                scene = Chunk10;
                break;
        }

        if (scene == null)
        {
            GD.Print($"No chunk exists at {coordinate}");
            return;
        }

        WorldChunk chunk = scene.Instantiate<WorldChunk>();
        chunk.ChunkCoordinate = coordinate;
        chunk.Position = new Vector2(
            coordinate.X * CHUNK_SIZE,
            coordinate.Y * CHUNK_SIZE
        );

        ChunksRoot.AddChild(chunk);
        loadedChunks.Add(coordinate, chunk);
    }

    private Vector2I GetChunkCoordinate(Vector2 worldPosition)
    {
        return new Vector2I(
            Mathf.FloorToInt(worldPosition.X / CHUNK_SIZE),
            Mathf.FloorToInt(worldPosition.Y / CHUNK_SIZE)
        );
    }

    private void OnPlayerEnteredChunk(Vector2I playerChunk)
    {
        for (int x = -LoadRadius; x <= LoadRadius; x++)
        {
            for (int y = -LoadRadius; y <= LoadRadius; y++)
            {
                LoadChunk(playerChunk + new Vector2I(x, y));
            }
        }
        List<Vector2I> chunksToUnload = new();

        foreach (var chunk in loadedChunks.Keys)
        {
            if (Mathf.Abs(chunk.X - playerChunk.X) > LoadRadius ||
                Mathf.Abs(chunk.Y - playerChunk.Y) > LoadRadius)
            {
                chunksToUnload.Add(chunk);
            }
        }

        foreach (var chunk in chunksToUnload)
        {
            UnloadChunk(chunk);
        }
    }

    private void UnloadChunk(Vector2I coordinate)
    {
        if (!loadedChunks.TryGetValue(coordinate, out WorldChunk chunk))
            return;

        chunk.QueueFree();
        loadedChunks.Remove(coordinate);
    }
}