using UnityEngine;
using System.Runtime.Serialization;

public class Vector2IntSerializationSurrogate : ISerializationSurrogate {

    // Method called to serialize a Vector2Int object

    public void GetObjectData (System.Object obj, SerializationInfo info, StreamingContext context) {

        Vector2Int v2i = (Vector2Int)obj;
        info.AddValue("x", v2i.x);
        info.AddValue("y", v2i.y);

    }

    // Method called to deserialize a Vector2Int object

    public System.Object SetObjectData (System.Object obj, SerializationInfo info,
                                        StreamingContext context, ISurrogateSelector selector) {

        Vector2Int v2i = (Vector2Int)obj;
        v2i.x = (int)info.GetValue("x", typeof(int));
        v2i.y = (int)info.GetValue("y", typeof(int));

        obj = v2i;

        return obj;

    }
}

public class Vector3IntSerializationSurrogate : ISerializationSurrogate {

    // Method called to serialize a Vector2Int object

    public void GetObjectData (System.Object obj, SerializationInfo info, StreamingContext context) {

        Vector3Int v3i = (Vector3Int)obj;
        info.AddValue("x", v3i.x);
        info.AddValue("y", v3i.y);
        info.AddValue("z", v3i.z);

    }

    // Method called to deserialize a Vector2Int object

    public System.Object SetObjectData (System.Object obj, SerializationInfo info,
                                        StreamingContext context, ISurrogateSelector selector) {

        Vector3Int v3i = (Vector3Int)obj;
        v3i.x = (int)info.GetValue("x", typeof(int));
        v3i.y = (int)info.GetValue("y", typeof(int));
        v3i.z = (int)info.GetValue("z", typeof(int));

        obj = v3i;

        return obj;

    }
}

public class Vector3SerializationSurrogate : ISerializationSurrogate {

    // Method called to serialize a Vector3 object

    public void GetObjectData (System.Object obj, SerializationInfo info, StreamingContext context) {

        Vector3 v3 = (Vector3)obj;
        info.AddValue("x", v3.x);
        info.AddValue("y", v3.y);
        info.AddValue("z", v3.z);

    }

    // Method called to deserialize a Vector3 object

    public System.Object SetObjectData (System.Object obj, SerializationInfo info,
                                        StreamingContext context, ISurrogateSelector selector) {

        Vector3 v3 = (Vector3)obj;
        v3.x = (float)info.GetValue("x", typeof(float));
        v3.y = (float)info.GetValue("y", typeof(float));
        v3.z = (float)info.GetValue("z", typeof(float));

        obj = v3;

        return obj;
    
    }
}

public class Vector2SerializationSurrogate : ISerializationSurrogate {

    // Method called to serialize a Vector3 object

    public void GetObjectData (System.Object obj, SerializationInfo info, StreamingContext context) {

        Vector3 v2 = (Vector2)obj;
        info.AddValue("x", v2.x);
        info.AddValue("y", v2.y);

    }

    // Method called to deserialize a Vector3 object

    public System.Object SetObjectData (System.Object obj, SerializationInfo info,
                                        StreamingContext context, ISurrogateSelector selector) {

        Vector2 v2 = (Vector2)obj;
        v2.x = (float)info.GetValue("x", typeof(float));
        v2.y = (float)info.GetValue("y", typeof(float));

        obj = v2;

        return obj;

    }
}