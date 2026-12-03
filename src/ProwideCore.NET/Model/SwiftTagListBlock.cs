using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace ProwideCore.Model;

/// <summary>
/// Base class for SWIFT blocks that contain a list of tags (fields).
/// Used by Block 3 (User Header), Block 4 (Body Text), Block 5 (Trailer), and User Blocks.
/// </summary>
public abstract class SwiftTagListBlock : SwiftBlock, IEnumerable<Tag>
{
    private readonly List<Tag> _tags = new();

    /// <summary>
    /// Gets the list of tags in this block.
    /// </summary>
    public IReadOnlyList<Tag> Tags => _tags;

    /// <summary>
    /// Gets the count of tags in this block.
    /// </summary>
    public int Count => _tags.Count;

    /// <inheritdoc />
    public override bool IsEmpty => _tags.Count == 0;

    /// <summary>
    /// Indexer to retrieve tag by index.
    /// </summary>
    public Tag this[int index] => _tags[index];

    /// <summary>
    /// Adds a tag to the block.
    /// </summary>
    public virtual SwiftTagListBlock Add(Tag tag)
    {
        if (tag == null) throw new ArgumentNullException(nameof(tag));
        _tags.Add(tag);
        return this;
    }

    /// <summary>
    /// Adds a tag with the specified name and value.
    /// </summary>
    public virtual SwiftTagListBlock Add(string name, string value)
    {
        return Add(new Tag(name, value));
    }

    /// <summary>
    /// Adds a range of tags.
    /// </summary>
    public virtual SwiftTagListBlock AddRange(IEnumerable<Tag> tags)
    {
        if (tags == null) throw new ArgumentNullException(nameof(tags));
        foreach (var tag in tags)
        {
            _tags.Add(tag);
        }
        return this;
    }

    /// <summary>
    /// Removes a tag instance from the block.
    /// </summary>
    public virtual bool Remove(Tag tag) => _tags.Remove(tag);

    /// <summary>
    /// Removes all tags with the given name.
    /// </summary>
    public virtual int RemoveAll(string name)
    {
        return _tags.RemoveAll(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <inheritdoc />
    public override void Clear() => _tags.Clear();

    /// <summary>
    /// Gets the first tag matching the given name (case-insensitive), or null if not found.
    /// </summary>
    public Tag? GetTagByName(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        return _tags.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets all tags matching the given name.
    /// </summary>
    public List<Tag> GetTagsByName(string name)
    {
        if (string.IsNullOrEmpty(name)) return new List<Tag>();
        return _tags.Where(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    /// <summary>
    /// Gets the value of the first tag matching the given name, or null if not found.
    /// </summary>
    public string? GetTagValue(string name)
    {
        return GetTagByName(name)?.Value;
    }

    /// <summary>
    /// Returns true if this block contains at least one tag with the specified name.
    /// </summary>
    public bool ContainsTag(string name)
    {
        return GetTagByName(name) != null;
    }

    /// <summary>
    /// Returns count of tags with the specified name.
    /// </summary>
    public int CountByName(string name)
    {
        if (string.IsNullOrEmpty(name)) return 0;
        return _tags.Count(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <inheritdoc />
    public IEnumerator<Tag> GetEnumerator() => _tags.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
