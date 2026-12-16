#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Writer
{
    /// <summary>
    /// A union type that can contain either text or image content fragments. This enables chat messages to include mixed content types, allowing users to send both text and images in a single message. Note: Image fragments are supported with the Palmyra X5 and Palmyra X6 models.
    /// </summary>
    public readonly partial struct CompositeContent : global::System.IEquatable<CompositeContent>
    {
        /// <summary>
        /// Represents a text content fragment within a chat message.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Writer.TextFragment? Text { get; init; }
#else
        public global::Writer.TextFragment? Text { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Text))]
#endif
        public bool IsText => Text != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Writer.TextFragment? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Writer.TextFragment PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        /// Represents an image content fragment within a chat message. Note: This content type is supported with the Palmyra X5 and Palmyra X6 models.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Writer.ImageFragment? Image { get; init; }
#else
        public global::Writer.ImageFragment? Image { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Image))]
#endif
        public bool IsImage => Image != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Writer.ImageFragment? value)
        {
            value = Image;
            return IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Writer.ImageFragment PickImage() => Image is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Image' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CompositeContent(global::Writer.TextFragment value) => new CompositeContent((global::Writer.TextFragment?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Writer.TextFragment?(CompositeContent @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public CompositeContent(global::Writer.TextFragment? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CompositeContent FromText(global::Writer.TextFragment? value) => new CompositeContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CompositeContent(global::Writer.ImageFragment value) => new CompositeContent((global::Writer.ImageFragment?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Writer.ImageFragment?(CompositeContent @this) => @this.Image;

        /// <summary>
        ///
        /// </summary>
        public CompositeContent(global::Writer.ImageFragment? value)
        {
            Image = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CompositeContent FromImage(global::Writer.ImageFragment? value) => new CompositeContent(value);

        /// <summary>
        ///
        /// </summary>
        public CompositeContent(
            global::Writer.TextFragment? text,
            global::Writer.ImageFragment? image
            )
        {
            Text = text;
            Image = image;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Image as object ??
            Text as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Text?.ToString() ??
            Image?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsText && !IsImage || !IsText && IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Writer.TextFragment, TResult>? text = null,
            global::System.Func<global::Writer.ImageFragment, TResult>? image = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0 && text != null)
            {
                return text(__value0);
            }
            else if (Image is { } __value1 && image != null)
            {
                return image(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Writer.TextFragment>? text = null,

            global::System.Action<global::Writer.ImageFragment>? image = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Image is { } __value1)
            {
                image?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Writer.TextFragment>? text = null,
            global::System.Action<global::Writer.ImageFragment>? image = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Image is { } __value1)
            {
                image?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Text,
                typeof(global::Writer.TextFragment),
                Image,
                typeof(global::Writer.ImageFragment),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(CompositeContent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Writer.TextFragment?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::Writer.ImageFragment?>.Default.Equals(Image, other.Image)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CompositeContent obj1, CompositeContent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CompositeContent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CompositeContent obj1, CompositeContent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CompositeContent o && Equals(o);
        }
    }
}
