
import { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import { getProducts } from "./ProductSlice";
import "./product.css";

const Product = () => {
  const dispatch = useDispatch();

  const { products, loading, error } = useSelector(
    (state) => state.products
  );

  const [search, setSearch] = useState("");

  useEffect(() => {
    dispatch(getProducts());
  }, [dispatch]);

  // Search products
  const productList = products.filter((product) =>
    `${product.productName} ${product.sku}`
      .toLowerCase()
      .includes(search.toLowerCase())
  );

  // Date formatting
  const formatDate = (date) => {
    if (!date) return "-";

    return new Date(date).toLocaleString("en-IN", {
      dateStyle: "medium",
      timeStyle: "short",
    });
  };

  return (
    <div className="container-fluid mt-4">
      <div className="card shadow-sm">

        <div className="card-header bg-white">
          <h5 className="mb-0">Product Management</h5>
        </div>

        <div className="card-body">

          <div className="row mb-3 align-items-center">

            <div className="col-md-6 mb-2">
              <button className="btn btn-success">
                <i className="bi bi-plus-circle"></i>
                {" "}Add Product
              </button>
            </div>

            <div className="col-md-5 mb-2">
              <input
                type="text"
                className="form-control"
                placeholder="Search Product Name / SKU..."
                value={search}
                onChange={(e) => setSearch(e.target.value)}
              />
            </div>

          </div>

          {/* Loading */}
          {loading && (
            <div className="text-center p-3">
              Loading products...
            </div>
          )}

          {/* Error */}
          {error && (
            <div className="alert alert-danger">
              {error}
              <button
                className="btn btn-sm btn-outline-danger ms-3"
                onClick={() => dispatch(getProducts())}
              >
                Retry
              </button>
            </div>
          )}

          {/* Product Table */}
          {!loading && !error && (
            <div className="table-responsive">

              <table className="table table-bordered table-striped table-hover align-middle product-table">

                <thead className="table-light">
                  <tr>
                    <th className="hide-column">Product ID</th>
                    <th>Product Name</th>
                    <th className="hide-column">Category ID</th>
                    <th className="hide-column">Brand ID</th>
                    <th>SKU</th>
                    <th>Barcode</th>
                    <th>Base Price</th>
                    <th>Tax %</th>
                    <th>Weight</th>
                    <th>Status</th>
                    <th>Created Date</th>
                    <th>Modified Date</th>
                    <th>Actions</th>
                  </tr>
                </thead>

                <tbody>
                  {productList.length > 0 ? (
                    productList.map((product) => (

                      <tr key={product.productId}>

                        <td className="hide-column">
                          {product.productId}
                        </td>

                        <td>{product.productName}</td>

                        <td className="hide-column">
                          {product.categoryId}
                        </td>

                        <td className="hide-column">
                          {product.brandId}
                        </td>

                        <td>{product.sku}</td>
                        <td>{product.barcode}</td>

                        <td>
                          ₹{Number(product.basePrice || 0).toFixed(2)}
                        </td>

                        <td>{product.taxPercentage}%</td>
                        <td>{product.weight} kg</td>

                        <td>
                          {product.status === "Active" ? (
                            <span className="badge bg-success">
                              Active
                            </span>
                          ) : (
                            <span className="badge bg-danger">
                              Inactive
                            </span>
                          )}
                        </td>

                        <td>{formatDate(product.createdDate)}</td>
                        <td>{formatDate(product.modifiedDate)}</td>

                        <td>
                          <button className="btn btn-sm btn-primary me-2">
                            View
                          </button>

                          <button className="btn btn-sm btn-primary me-2">
                            Edit
                          </button>

                          <button className="btn btn-sm btn-danger">
                            Delete
                          </button>
                        </td>

                      </tr>

                    ))
                  ) : (
                    <tr>
                      <td colSpan="13" className="text-center">
                        No products found.
                      </td>
                    </tr>
                  )}
                </tbody>

              </table>
            </div>
          )}

        </div>
      </div>
    </div>
  );
};

export default Product;
