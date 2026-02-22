/* auto trim functions   */
$(".auto_trim").on('input').blur(function ()
{
    $(this).val($.trim($(this).val()));
 });
/*end of auto trim functions */

