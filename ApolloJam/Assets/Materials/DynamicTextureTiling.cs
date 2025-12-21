/*
	真主
     穆罕默德 真主啊，为我们的大师穆罕默德和他的家人祈祷与和平 77 85 72 65 77 77 65 68 32 
         83 104 97 104 122 97 105 98	
*/
using UnityEngine;

[ExecuteAlways]
public class DynamicTextureTiling : MonoBehaviour
{
    // Reference to the original material with the texture
    [SerializeField] Vector2 additionalTweaking = new Vector2(1f, 1f);
    private Material originalMaterial;
    private Material materialInstance;

    void Start()
    {

        if(GetComponent<Renderer>().sharedMaterial == null)
        {    
            enabled = false;
            return;
        }

        // Ensure we have a material
        originalMaterial = GetComponent<Renderer>().sharedMaterial;

        // Create a new material instance for this object
        materialInstance = new Material(originalMaterial);

        // Apply the new material to the object
        GetComponent<Renderer>().material = materialInstance;

        // Get the initial scale of the object
        Vector3 initialScale = transform.localScale;

        // Set the texture tiling based on the initial scale
        SetTextureTiling(materialInstance, initialScale);
    }

    void Update()
    {
        // Adjust texture tiling based on the current scale
        SetTextureTiling(originalMaterial, transform.localScale);
    }

    void SetTextureTiling(Material material, Vector3 scale)
    {
        // Calculate tiling based on the scale
        Vector2 tiling = new Vector2(scale.x * additionalTweaking.x, scale.z * additionalTweaking.y);

        // Apply tiling to the material
        materialInstance.mainTextureScale = tiling;
    }
}
