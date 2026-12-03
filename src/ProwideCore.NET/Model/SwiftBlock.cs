using System;

namespace ProwideCore.Model;

/// <summary>
/// Abstract base class for SWIFT message blocks.
/// SWIFT messages contain 5 standard blocks:
/// Block 1: Basic Header
/// Block 2: Application Header
/// Block 3: User Header
/// Block 4: Text
/// Block 5: Trailer
/// </summary>
public abstract class SwiftBlock
{
    /// <summary>
    /// Gets the block number (1 to 5) or null for user-defined blocks.
    /// </summary>
    public abstract int? BlockNumber { get; }

    /// <summary>
    /// Gets the block name identifier (e.g., "1", "2", "3", "4", "5", "S").
    /// </summary>
    public virtual string BlockName => BlockNumber?.ToString() ?? string.Empty;

    /// <summary>
    /// Gets whether this block contains no data.
    /// </summary>
    public abstract bool IsEmpty { get; }

    /// <summary>
    /// Clears all content from this block.
    /// </summary>
    public abstract void Clear();
}
