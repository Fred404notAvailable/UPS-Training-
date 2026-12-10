const FALLBACK_IMG = 'https://placehold.co/300x200?text=Image+Unavailable';

function formatPrice(value) {
  const num = Number(value);
  if (Number.isNaN(num)) return '₹0.00';
  return new Intl.NumberFormat('en-IN', {
    style: 'currency',
    currency: 'INR',
    minimumFractionDigits: 2,
  }).format(num);
}

export default function ProductTable({
  products,
  loading,
  onEdit,
  onDelete,
  onPreviewImage,
  deletingId,
}) {
  if (loading) {
    return (
      <div className="table-empty">
        <p>Loading products from SQL Server...</p>
      </div>
    );
  }

  if (!products.length) {
    return (
      <div className="table-empty">
        <p>No products found. Click “+ Add Product” to create your first product.</p>
      </div>
    );
  }

  return (
    <div className="table-wrapper">
      <table className="product-table">
        <thead>
          <tr>
            <th style={{ width: '64px' }}>ID</th>
            <th style={{ width: '110px' }}>Thumbnail</th>
            <th>Product</th>
            <th style={{ width: '130px' }}>Price</th>
            <th>All Product Images</th>
            <th style={{ width: '165px' }}>Actions</th>
          </tr>
        </thead>
        <tbody>
          {products.map((product) => {
            const childImages = product.images || [];
            const allImages =
              childImages.length > 0
                ? childImages
                : product.imageUrl
                  ? [{ id: `primary-${product.id}`, imageUrl: product.imageUrl }]
                  : [];

            const primaryThumb = product.imageUrl || allImages[0]?.imageUrl || FALLBACK_IMG;

            return (
              <tr key={product.id}>
                <td className="cell-id">#{product.id}</td>
                <td>
                  <button
                    type="button"
                    className="thumb-btn"
                    onClick={() => onPreviewImage(primaryThumb, `${product.name} — Primary`)}
                    title="Click to enlarge"
                  >
                    <img
                      src={primaryThumb}
                      alt={product.name}
                      className="primary-thumb"
                      onError={(e) => {
                        e.currentTarget.src = FALLBACK_IMG;
                      }}
                    />
                  </button>
                </td>
                <td>
                  <div className="product-name">{product.name}</div>
                  <div className="product-desc">
                    {product.description || <span className="muted">No description</span>}
                  </div>
                </td>
                <td className="cell-price">{formatPrice(product.price)}</td>
                <td>
                  <div className="gallery-cell">
                    <div className="gallery-strip">
                      {allImages.map((img, idx) => (
                        <button
                          key={img.id ?? idx}
                          type="button"
                          className="gallery-thumb-btn"
                          onClick={() =>
                            onPreviewImage(img.imageUrl, `${product.name} — Image ${idx + 1}`)
                          }
                          title={`Image ${idx + 1}: ${img.imageUrl}`}
                        >
                          <img
                            src={img.imageUrl}
                            alt={`${product.name} ${idx + 1}`}
                            className="gallery-thumb"
                            onError={(e) => {
                              e.currentTarget.src = FALLBACK_IMG;
                            }}
                          />
                        </button>
                      ))}
                    </div>
                    <span className="image-count-badge">
                      {allImages.length} {allImages.length === 1 ? 'image' : 'images'}
                    </span>
                  </div>
                </td>
                <td>
                  <div className="action-buttons">
                    <button
                      type="button"
                      className="btn btn-secondary btn-sm"
                      onClick={() => onEdit(product)}
                    >
                      Edit
                    </button>
                    <button
                      type="button"
                      className="btn btn-danger btn-sm"
                      onClick={() => onDelete(product)}
                      disabled={deletingId === product.id}
                    >
                      {deletingId === product.id ? 'Deleting...' : 'Delete'}
                    </button>
                  </div>
                </td>
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}
