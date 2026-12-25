const Category = () => {
  return (
    <>
      <div className="container mt-4">
        <div className="row">
          <div className="col-md-6">
           <label htmlFor="categoryName" className="form-label">
              Category Name
            </label>
            <input
              type="text"
              className="form-control"
              id="categoryName"
              placeholder="Enter category name"
            />
          </div>
        </div>
      </div>
    </>
  );
};

export default Category;
