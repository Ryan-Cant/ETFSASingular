<div id="body">
   
  <input type="text" placeholder="UserName" id="txtUserName" value="superu" />
  <input type="text" placeholder="Password" id="txtPassword" value="p" />
  <button type="button" onclick="Login()">Login</button>






</div>

<script type="text/javascript">

  function Login() {

    $.ajax({
      type: 'POST',
      url: 'api/security?UserName=' + $('#txtUserName').val() + '&Password=' + $('#txtPassword').val(),
      contentType: 'application/json',
      success: function (data) {
        var x = 1;
        alert(data.AuthToken);
      },
      error: function (jqXHR, textStatus, error) {
        var x = 1;
      }
    });

  }

</script>
