import { useState } from 'react';

const FALLBACK_IMG = 'https://placehold.co/300x200?text=No+Image';

function buildDemoUrls(productName) {
  const label = encodeURIComponent((productName || 'Product').trim() || 'Product');
  return [
    `https://placehold.co/300x200?text=${label}+Front`,
    `https://placehold.co/300x200?text=${label}+Side`,
    `https://placehold.co/300x200?text=${label}+Detail`,
  ];
}

export default function ProductFormModal({ product, onClose, onSave, saving }) {
  const isEditing = Boolean(product);
  const existingImages = (product?.images || []).map((img) => img.imageUrl);

  const [name, setName] = useState(product?.name || '');
  const [description, setDescription] = useState(product?.description || '');
  const [price, setPrice] = useState(product?.price !== undefined ? String(product.price) : '');
  const [imageUrl, setImageUrl] = useState(product?.imageUrl || '');
  const [imageUrls, setImageUrls] = useState(() => {
    if (product) {
      return existingImages.length > 0 ? existingImages : [product.imageUrl || ''];
    }
    return [
      'https://placehold.co/300x200?text=Product+Front',
      'https://placehold.co/300x200?text=Product+Side',
    ];
  });
  const [error, setError] = useState('');

  const handleImageChange = (index, value) => {
    setImageUrls((prev) => prev.map((item, idx) => (idx === index ? value : item)));
  };

  const handleAddImageField = () => {
    setImageUrls((prev) => [...prev, '']);
  };

  const handleRemoveImageField = (index) => {
    setImageUrls((prev) => {
      const next = prev.filter((_, idx) => idx !== index);
      return next.length > 0 ? next : [''];
    });
  };

  const handleFillDemoPlaceholders = () => {
    const demoUrls = buildDemoUrls(name);
    setImageUrl(demoUrls[0]);
    setImageUrls(demoUrls);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    if (!name.trim()) {
      setError('Product name is required.');
      return;
    }

    const numericPrice = Number(price);
    if (price === '' || Number.isNaN(numericPrice) || numericPrice < 0) {
      setError('Please enter a valid non-negative price.');
      return;
    }

    const cleanedUrls = imageUrls.map((u) => u.trim()).filter(Boolean);
    const primary = imageUrl.trim() || cleanedUrls[0] || buildDemoUrls(name)[0];
    const finalGallery = cleanedUrls.length > 0 ? cleanedUrls : [primary];

    await onSave({
      name: name.trim(),
      description: description.trim() || null,
      price: numericPrice,
      imageUrl: primary,
      imageUrls: finalGallery,
    });
  };

  return (
    <div className="modal-backdrop" role="dialog" aria-modal="true">
      <div className="modal-card">
        <div className="modal-header">
          <h2>{isEditing ? `Edit Product #${product.id}` : 'Add New Product'}</h2>
          <button
            type="button"
            className="btn-icon"
            onClick={onClose}
            aria-label="Close modal"
            disabled={saving}
          >
            ✕
          </button>
        </div>

        {error && (
          <div className="alert alert-error" role="alert">
            {error}
          </div>
        )}

        <form onSubmit={handleSubmit} className="product-form">
          <div className="form-row">
            <div className="form-group">
              <label htmlFor="prod-name">Product Name *</label>
              <input
                id="prod-name"
                type="text"
                value={name}
                onChange={(e) => setName(e.target.value)}
                placeholder="e.g. Wireless Headphones"
                maxLength={100}
                disabled={saving}
              />
            </div>

            <div className="form-group form-group-price">
              <label htmlFor="prod-price">Price (₹) *</label>
              <input
                id="prod-price"
                type="number"
                step="0.01"
                min="0"
                value={price}
                onChange={(e) => setPrice(e.target.value)}
                placeholder="4999.00"
                disabled={saving}
              />
            </div>
          </div>

          <div className="form-group">
            <label htmlFor="prod-desc">Description</label>
            <textarea
              id="prod-desc"
              rows={2}
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              placeholder="Short product description..."
              maxLength={500}
              disabled={saving}
            />
          </div>

          <div className="form-group">
            <div className="label-row">
              <label htmlFor="prod-primary-img">Primary Thumbnail URL</label>
              <button
                type="button"
                className="btn-link"
                onClick={handleFillDemoPlaceholders}
                disabled={saving}
              >
                Use Demo Placeholder Images
              </button>
            </div>
            <input
              id="prod-primary-img"
              type="text"
              value={imageUrl}
              onChange={(e) => setImageUrl(e.target.value)}
              placeholder="Defaults to first gallery image or demo placeholder"
              maxLength={500}
              disabled={saving}
            />
          </div>

          <div className="form-group">
            <div className="label-row">
              <label>Product Gallery Images</label>
              <button
                type="button"
                className="btn btn-secondary btn-sm"
                onClick={handleAddImageField}
                disabled={saving}
              >
                + Add Image URL
              </button>
            </div>

            <div className="image-inputs-list">
              {imageUrls.map((url, index) => (
                <div key={index} className="image-input-row">
                  <img
                    src={url.trim() || FALLBACK_IMG}
                    alt={`Preview ${index + 1}`}
                    className="mini-preview"
                    onError={(e) => {
                      e.currentTarget.src = FALLBACK_IMG;
                    }}
                  />
                  <input
                    type="text"
                    value={url}
                    onChange={(e) => handleImageChange(index, e.target.value)}
                    placeholder={`Image URL #${index + 1} (e.g. https://placehold.co/300x200)`}
                    maxLength={500}
                    disabled={saving}
                  />
                  <button
                    type="button"
                    className="btn btn-danger btn-sm"
                    onClick={() => handleRemoveImageField(index)}
                    disabled={saving || imageUrls.length === 1}
                    title="Remove image"
                  >
                    Remove
                  </button>
                </div>
              ))}
            </div>
          </div>

          <div className="modal-footer">
            <button
              type="button"
              className="btn btn-secondary"
              onClick={onClose}
              disabled={saving}
            >
              Cancel
            </button>
            <button type="submit" className="btn btn-primary" disabled={saving}>
              {saving ? 'Saving...' : isEditing ? 'Save Changes' : 'Create Product'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
