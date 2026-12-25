
import React from "react";

const Registeration = () => {
  const handleSubmit = (e) => {
    e.preventDefault();

    const formData = new FormData(e.target);
    const data = Object.fromEntries(formData.entries());

    console.log("Registration Data:", data);
  };

  return (
    <div className="container mt-4 mb-4">
      <div className="card shadow-sm">
        <div className="card-header bg-primary text-white">
          <h4 className="mb-0">User Registration</h4>
        </div>

        <div className="card-body">
          <form onSubmit={handleSubmit}>
            <div className="row g-3">

              {/* Full Name */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">Full Name *</label>
                <input
                  type="text"
                  name="fullName"
                  className="form-control"
                  placeholder="Enter full name"
                  required
                />
              </div>

              {/* Email */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">Email Address *</label>
                <input
                  type="email"
                  name="email"
                  className="form-control"
                  placeholder="Enter email address"
                  required
                />
              </div>

              {/* Mobile */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">Mobile Number *</label>
                <input
                  type="tel"
                  name="mobile"
                  className="form-control"
                  placeholder="Enter mobile number"
                  pattern="[0-9]{10}"
                  maxLength="10"
                  required
                />
              </div>

              {/* Gender */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">Gender *</label>
                <select
                  name="gender"
                  className="form-select"
                  required
                  defaultValue=""
                >
                  <option value="" disabled>Select gender</option>
                  <option value="Male">Male</option>
                  <option value="Female">Female</option>
                  <option value="Other">Other</option>
                </select>
              </div>

              {/* Date of Birth */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">Date of Birth *</label>
                <input
                  type="date"
                  name="dob"
                  className="form-control"
                  required
                />
              </div>

              {/* Address */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">Address *</label>
                <textarea
                  name="address"
                  className="form-control"
                  rows="2"
                  placeholder="Enter address"
                  required
                />
              </div>

              {/* City */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">City *</label>
                <input
                  type="text"
                  name="city"
                  className="form-control"
                  placeholder="Enter city"
                  required
                />
              </div>

              {/* State */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">State *</label>
                <input
                  type="text"
                  name="state"
                  className="form-control"
                  placeholder="Enter state"
                  required
                />
              </div>

              {/* Country */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">Country *</label>
                <select
                  name="country"
                  className="form-select"
                  required
                  defaultValue=""
                >
                  <option value="" disabled>Select country</option>
                  <option value="India">India</option>
                  <option value="USA">USA</option>
                  <option value="UK">UK</option>
                  <option value="Canada">Canada</option>
                </select>
              </div>

              {/* PIN Code */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">PIN Code *</label>
                <input
                  type="text"
                  name="pinCode"
                  className="form-control"
                  placeholder="Enter PIN code"
                  pattern="[0-9]{6}"
                  maxLength="6"
                  required
                />
              </div>

              {/* Password */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">Password *</label>
                <input
                  type="password"
                  name="password"
                  className="form-control"
                  placeholder="Enter password"
                  minLength="8"
                  required
                />
              </div>

              {/* Confirm Password */}
              <div className="col-12 col-md-6 col-lg-6">
                <label className="form-label">Confirm Password *</label>
                <input
                  type="password"
                  name="confirmPassword"
                  className="form-control"
                  placeholder="Confirm password"
                  minLength="8"
                  required
                />
              </div>

              {/* Terms */}
              <div className="col-12">
                <div className="form-check">
                  <input
                    type="checkbox"
                    name="terms"
                    className="form-check-input"
                    id="terms"
                    required
                  />
                  <label className="form-check-label" htmlFor="terms">
                    I agree to the Terms and Conditions *
                  </label>
                </div>
              </div>

              {/* Buttons */}
              <div className="col-12">
                <button type="submit" className="btn btn-primary me-2">
                  Register
                </button>
                <button type="reset" className="btn btn-secondary">
                  Reset
                </button>
              </div>

            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default Registeration;
