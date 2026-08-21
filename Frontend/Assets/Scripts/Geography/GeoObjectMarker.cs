using UnityEngine;

namespace ThreeDEducation.Geography
{
    /// <summary>
    /// Вешается на GameObject географического объекта на сфере (страна, город, гора и т.д.).
    /// Raycast от ObjectSelector находит этот компонент, чтобы узнать Id/Type объекта в backend.
    /// </summary>
    public class GeoObjectMarker : MonoBehaviour
    {
        [SerializeField] private int objectId;
        [SerializeField] private string objectType; // "Country" | "City" | "Mountain" | "River" | "Lake" | "Ocean" | "Sea"

        public int ObjectId => objectId;
        public string ObjectType => objectType;

        public void Initialize(int id, string type)
        {
            objectId = id;
            objectType = type;
        }
    }
}
